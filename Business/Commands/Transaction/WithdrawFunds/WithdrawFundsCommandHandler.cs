using MediatR;
using TransactionApi.Business.Common.Mappings;
using TransactionApi.Business.Common.Services;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Data;
using TransactionApi.Entities;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Transaction.WithdrawFunds
{
    public class WithdrawFundsCommandHandler : IRequestHandler<WithdrawFundsCommand, TransactionDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ITransactionBusinessRules _transactionBusinessRules;
        private readonly ITransactionReferenceGenerator _transactionReferenceGenerator;

        public WithdrawFundsCommandHandler(
            ApplicationDbContext dbContext,
            ITransactionBusinessRules transactionBusinessRules,
            ITransactionReferenceGenerator transactionReferenceGenerator)
        {
            _dbContext = dbContext;
            _transactionBusinessRules = transactionBusinessRules;
            _transactionReferenceGenerator = transactionReferenceGenerator;
        }

        public async Task<TransactionDetailsDto> Handle(WithdrawFundsCommand request, CancellationToken cancellationToken)
        {
            var totalDebit = request.Amount + request.FeeAmount + request.TaxAmount;
            _transactionBusinessRules.EnsurePositiveNetAmount(request.Amount);

            var sourceAccount = await _transactionBusinessRules.GetActiveSourceAccountAsync(request.SourceAccountId, cancellationToken);
            await _transactionBusinessRules.EnsureWithinDailyTransferLimitAsync(sourceAccount, totalDebit, cancellationToken);
            _transactionBusinessRules.EnsureSufficientFunds(sourceAccount, totalDebit);

            var sourceBalanceBefore = sourceAccount.Balance;
            sourceAccount.Balance -= totalDebit;
            sourceAccount.AvailableBalance -= totalDebit;
            sourceAccount.LastTransactionAtUtc = DateTime.UtcNow;

            var transaction = new BankTransaction
            {
                TransactionReference = _transactionReferenceGenerator.Generate(),
                ExternalReference = request.ExternalReference?.Trim(),
                SourceAccountId = sourceAccount.Id,
                TransactionType = TransactionType.Withdrawal,
                TransactionStatus = TransactionStatus.Completed,
                Channel = request.Channel,
                Amount = request.Amount,
                FeeAmount = request.FeeAmount,
                TaxAmount = request.TaxAmount,
                ExchangeRate = 1,
                SourceCurrency = sourceAccount.Currency,
                DestinationCurrency = sourceAccount.Currency,
                SourceBalanceBefore = sourceBalanceBefore,
                SourceBalanceAfter = sourceAccount.Balance,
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
            return transaction.ToDetailsDto();
        }
    }
}
