using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Data;
using TransactionApi.Entities;
using TransactionApi.Enums;

namespace TransactionApi.Business.Common.Services
{
    public interface ITransactionBusinessRules
    {
        Task<Account> GetActiveSourceAccountAsync(int accountId, CancellationToken cancellationToken);
        Task<Account> GetActiveDestinationAccountAsync(int accountId, CancellationToken cancellationToken);
        Task<Beneficiary> GetValidBeneficiaryAsync(int beneficiaryId, int customerId, CancellationToken cancellationToken);
        void EnsureCurrencyMatch(string sourceCurrency, string destinationCurrency, string operationName);
        void EnsurePositiveNetAmount(decimal amount);
        void EnsureSufficientFunds(Account sourceAccount, decimal totalDebit);
        Task EnsureWithinDailyTransferLimitAsync(Account sourceAccount, decimal amountToApply, CancellationToken cancellationToken);
    }

    public class TransactionBusinessRules : ITransactionBusinessRules
    {
        private readonly ApplicationDbContext _dbContext;

        public TransactionBusinessRules(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Account> GetActiveSourceAccountAsync(int accountId, CancellationToken cancellationToken)
        {
            var account = await _dbContext.Accounts
                .SingleOrDefaultAsync(x => x.Id == accountId, cancellationToken);

            if (account is null)
            {
                throw new NotFoundException($"Source account with id {accountId} was not found.");
            }

            EnsureAccountIsActive(account, "Source");
            return account;
        }

        public async Task<Account> GetActiveDestinationAccountAsync(int accountId, CancellationToken cancellationToken)
        {
            var account = await _dbContext.Accounts
                .SingleOrDefaultAsync(x => x.Id == accountId, cancellationToken);

            if (account is null)
            {
                throw new NotFoundException($"Destination account with id {accountId} was not found.");
            }

            EnsureAccountIsActive(account, "Destination");
            return account;
        }

        public async Task<Beneficiary> GetValidBeneficiaryAsync(int beneficiaryId, int customerId, CancellationToken cancellationToken)
        {
            var beneficiary = await _dbContext.Beneficiaries
                .SingleOrDefaultAsync(x => x.Id == beneficiaryId, cancellationToken);

            if (beneficiary is null)
            {
                throw new NotFoundException($"Beneficiary with id {beneficiaryId} was not found.");
            }

            if (beneficiary.CustomerId != customerId)
            {
                throw new BusinessRuleException("The beneficiary does not belong to the source account owner.");
            }

            if (!beneficiary.IsActive)
            {
                throw new BusinessRuleException("The beneficiary is inactive.");
            }

            return beneficiary;
        }

        public void EnsureCurrencyMatch(string sourceCurrency, string destinationCurrency, string operationName)
        {
            if (!string.Equals(sourceCurrency, destinationCurrency, StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException($"{operationName} supports same-currency operations only.");
            }
        }

        public void EnsurePositiveNetAmount(decimal amount)
        {
            if (amount <= 0)
            {
                throw new BusinessRuleException("Transaction amount must be greater than zero.");
            }
        }

        public void EnsureSufficientFunds(Account sourceAccount, decimal totalDebit)
        {
            var drawableAmount = sourceAccount.AvailableBalance + (sourceAccount.IsOverdraftAllowed ? sourceAccount.CreditLimit : 0m);

            if (drawableAmount < totalDebit)
            {
                throw new BusinessRuleException("Insufficient available funds.");
            }
        }

        public async Task EnsureWithinDailyTransferLimitAsync(Account sourceAccount, decimal amountToApply, CancellationToken cancellationToken)
        {
            if (sourceAccount.DailyTransferLimit <= 0)
            {
                return;
            }

            var todayStart = DateTime.UtcNow.Date;
            var todayEnd = todayStart.AddDays(1);

            var totalOutgoingToday = await _dbContext.BankTransactions
                .Where(x =>
                    x.SourceAccountId == sourceAccount.Id &&
                    x.TransactionStatus == TransactionStatus.Completed &&
                    (x.TransactionType == TransactionType.Transfer || x.TransactionType == TransactionType.Withdrawal) &&
                    x.InitiatedAtUtc >= todayStart &&
                    x.InitiatedAtUtc < todayEnd)
                .SumAsync(x => x.Amount + x.FeeAmount + x.TaxAmount, cancellationToken);

            if (totalOutgoingToday + amountToApply > sourceAccount.DailyTransferLimit)
            {
                throw new BusinessRuleException("The account's daily transfer limit would be exceeded.");
            }
        }

        private static void EnsureAccountIsActive(Account account, string accountRole)
        {
            if (!account.CustomerId.Equals(default(int)) && account.Status != AccountStatus.Active)
            {
                throw new BusinessRuleException($"{accountRole} account must be active to perform this operation.");
            }
        }
    }
}
