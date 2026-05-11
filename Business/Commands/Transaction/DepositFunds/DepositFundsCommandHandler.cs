using MediatR;
using TransactionApi.Business.Common.Mappings;
using TransactionApi.Business.Common.Services;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Data;
using TransactionApi.Entities;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Transaction.DepositFunds
{
    public class DepositFundsCommandHandler : IRequestHandler<DepositFundsCommand, TransactionDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ITransactionBusinessRules _transactionBusinessRules;
        private readonly ITransactionReferenceGenerator _transactionReferenceGenerator;

        public DepositFundsCommandHandler(
            ApplicationDbContext dbContext,
            ITransactionBusinessRules transactionBusinessRules,
            ITransactionReferenceGenerator transactionReferenceGenerator)
        {
            _dbContext = dbContext;
            _transactionBusinessRules = transactionBusinessRules;
            _transactionReferenceGenerator = transactionReferenceGenerator;
        }

        public async Task<TransactionDetailsDto> Handle(DepositFundsCommand request, CancellationToken cancellationToken)
        {
            var destinationAccount = await _transactionBusinessRules.GetActiveDestinationAccountAsync(
                request.DestinationAccountId,
                cancellationToken);

            _transactionBusinessRules.EnsurePositiveNetAmount(request.Amount);

            var destinationBalanceBefore = destinationAccount.Balance;
            destinationAccount.Balance += request.Amount;
            destinationAccount.AvailableBalance += request.Amount;
            destinationAccount.LastTransactionAtUtc = DateTime.UtcNow;

            var transaction = new BankTransaction
            {
                TransactionReference = _transactionReferenceGenerator.Generate(),
                ExternalReference = request.ExternalReference?.Trim(),
                DestinationAccountId = destinationAccount.Id,
                TransactionType = TransactionType.Deposit,
                TransactionStatus = TransactionStatus.Completed,
                Channel = request.Channel,
                Amount = request.Amount,
                FeeAmount = 0,
                TaxAmount = 0,
                ExchangeRate = 1,
                SourceCurrency = destinationAccount.Currency,
                DestinationCurrency = destinationAccount.Currency,
                DestinationBalanceBefore = destinationBalanceBefore,
                DestinationBalanceAfter = destinationAccount.Balance,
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

            transaction.DestinationAccount = destinationAccount;
            return transaction.ToDetailsDto();
        }
    }
}
