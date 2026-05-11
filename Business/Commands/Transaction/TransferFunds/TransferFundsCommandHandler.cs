using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Common.Mappings;
using TransactionApi.Business.Common.Services;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Data;
using TransactionApi.Entities;
using TransactionApi.Enums;
using AccountEntity = TransactionApi.Entities.Account;
using BeneficiaryEntity = TransactionApi.Entities.Beneficiary;

namespace TransactionApi.Business.Commands.Transaction.TransferFunds
{
    public class TransferFundsCommandHandler : IRequestHandler<TransferFundsCommand, TransactionDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ITransactionBusinessRules _transactionBusinessRules;
        private readonly ITransactionReferenceGenerator _transactionReferenceGenerator;

        public TransferFundsCommandHandler(
            ApplicationDbContext dbContext,
            ITransactionBusinessRules transactionBusinessRules,
            ITransactionReferenceGenerator transactionReferenceGenerator)
        {
            _dbContext = dbContext;
            _transactionBusinessRules = transactionBusinessRules;
            _transactionReferenceGenerator = transactionReferenceGenerator;
        }

        public async Task<TransactionDetailsDto> Handle(TransferFundsCommand request, CancellationToken cancellationToken)
        {
            var totalDebit = request.Amount + request.FeeAmount + request.TaxAmount;
            _transactionBusinessRules.EnsurePositiveNetAmount(request.Amount);

            var sourceAccount = await _transactionBusinessRules.GetActiveSourceAccountAsync(request.SourceAccountId, cancellationToken);
            await _transactionBusinessRules.EnsureWithinDailyTransferLimitAsync(sourceAccount, totalDebit, cancellationToken);
            _transactionBusinessRules.EnsureSufficientFunds(sourceAccount, totalDebit);

            AccountEntity? destinationAccount = null;
            BeneficiaryEntity? beneficiary = null;
            decimal? destinationBalanceBefore = null;
            decimal? destinationBalanceAfter = null;
            string destinationCurrency;

            if (request.DestinationAccountId.HasValue)
            {
                destinationAccount = await _transactionBusinessRules.GetActiveDestinationAccountAsync(
                    request.DestinationAccountId.Value,
                    cancellationToken);

                if (destinationAccount.Id == sourceAccount.Id)
                {
                    throw new BusinessRuleException("Source and destination accounts must be different.");
                }

                _transactionBusinessRules.EnsureCurrencyMatch(
                    sourceAccount.Currency,
                    destinationAccount.Currency,
                    "Internal transfer");

                destinationBalanceBefore = destinationAccount.Balance;
                destinationAccount.Balance += request.Amount;
                destinationAccount.AvailableBalance += request.Amount;
                destinationAccount.LastTransactionAtUtc = DateTime.UtcNow;
                destinationBalanceAfter = destinationAccount.Balance;
                destinationCurrency = destinationAccount.Currency;
            }
            else
            {
                beneficiary = await _transactionBusinessRules.GetValidBeneficiaryAsync(
                    request.BeneficiaryId!.Value,
                    sourceAccount.CustomerId,
                    cancellationToken);

                _transactionBusinessRules.EnsureCurrencyMatch(
                    sourceAccount.Currency,
                    beneficiary.Currency,
                    "Beneficiary transfer");

                destinationCurrency = beneficiary.Currency;
            }

            var sourceBalanceBefore = sourceAccount.Balance;
            sourceAccount.Balance -= totalDebit;
            sourceAccount.AvailableBalance -= totalDebit;
            sourceAccount.LastTransactionAtUtc = DateTime.UtcNow;

            var transaction = new BankTransaction
            {
                TransactionReference = _transactionReferenceGenerator.Generate(),
                ExternalReference = request.ExternalReference?.Trim(),
                SourceAccountId = sourceAccount.Id,
                DestinationAccountId = destinationAccount?.Id,
                BeneficiaryId = beneficiary?.Id,
                TransactionType = TransactionType.Transfer,
                TransactionStatus = TransactionStatus.Completed,
                Channel = request.Channel,
                Amount = request.Amount,
                FeeAmount = request.FeeAmount,
                TaxAmount = request.TaxAmount,
                ExchangeRate = 1,
                SourceCurrency = sourceAccount.Currency,
                DestinationCurrency = destinationCurrency,
                SourceBalanceBefore = sourceBalanceBefore,
                SourceBalanceAfter = sourceAccount.Balance,
                DestinationBalanceBefore = destinationBalanceBefore,
                DestinationBalanceAfter = destinationBalanceAfter,
                Description = request.Description?.Trim(),
                Remarks = request.Remarks?.Trim(),
                InitiatedAtUtc = DateTime.UtcNow,
                ProcessedAtUtc = DateTime.UtcNow,
                ApprovedAtUtc = DateTime.UtcNow,
                ValueDateUtc = request.ValueDateUtc ?? DateTime.UtcNow,
                CreatedBy = request.CreatedBy?.Trim(),
                ApprovedBy = request.ApprovedBy?.Trim() ?? request.CreatedBy?.Trim(),
                ClientIpAddress = request.ClientIpAddress?.Trim(),
                DeviceId = request.DeviceId?.Trim(),
                CorrelationId = request.CorrelationId?.Trim()
            };

            _dbContext.BankTransactions.Add(transaction);
            await _dbContext.SaveChangesAsync(cancellationToken);

            transaction.SourceAccount = sourceAccount;
            transaction.DestinationAccount = destinationAccount;
            transaction.Beneficiary = beneficiary;

            return transaction.ToDetailsDto();
        }
    }
}
