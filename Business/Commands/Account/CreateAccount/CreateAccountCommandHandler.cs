using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Common.Services;
using TransactionApi.Business.Queries.Account.Models;
using TransactionApi.Data;
using TransactionApi.Entities;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Account.CreateAccount
{
    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, AccountDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IAccountNumberGenerator _accountNumberGenerator;

        public CreateAccountCommandHandler(
            ApplicationDbContext dbContext,
            IAccountNumberGenerator accountNumberGenerator)
        {
            _dbContext = dbContext;
            _accountNumberGenerator = accountNumberGenerator;
        }

        public async Task<AccountDetailsDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var customer = await _dbContext.Customers
                .SingleOrDefaultAsync(x => x.Id == request.CustomerId, cancellationToken);

            if (customer is null)
            {
                throw new NotFoundException($"Customer with id {request.CustomerId} was not found.");
            }

            if (!customer.IsActive)
            {
                throw new BusinessRuleException("Account cannot be created for an inactive customer.");
            }

            if (customer.KycStatus != KycStatus.Verified)
            {
                throw new BusinessRuleException("Customer KYC must be verified before creating an account.");
            }

            string accountNumber;
            do
            {
                accountNumber = _accountNumberGenerator.GenerateAccountNumber();
            }
            while (await _dbContext.Accounts.AnyAsync(x => x.AccountNumber == accountNumber, cancellationToken));

            string iban;
            do
            {
                iban = _accountNumberGenerator.GenerateIban(customer.Country, request.BranchCode, accountNumber);
            }
            while (await _dbContext.Accounts.AnyAsync(x => x.Iban == iban, cancellationToken));

            var account = new Entities.Account
            {
                CustomerId = request.CustomerId,
                AccountNumber = accountNumber,
                Iban = iban,
                Currency = request.Currency.Trim().ToUpperInvariant(),
                BranchCode = request.BranchCode.Trim().ToUpperInvariant(),
                AccountType = request.AccountType,
                Status = AccountStatus.PendingActivation,
                Balance = request.InitialDeposit,
                AvailableBalance = request.InitialDeposit,
                CreditLimit = request.CreditLimit,
                DailyTransferLimit = request.DailyTransferLimit,
                IsOverdraftAllowed = request.IsOverdraftAllowed,
                InterestRate = request.InterestRate,
                OpenedAtUtc = DateTime.UtcNow
            };

            _dbContext.Accounts.Add(account);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Map(account);
        }

        private static AccountDetailsDto Map(Entities.Account account)
        {
            return new AccountDetailsDto
            {
                Id = account.Id,
                CustomerId = account.CustomerId,
                AccountNumber = account.AccountNumber,
                Iban = account.Iban,
                Currency = account.Currency,
                BranchCode = account.BranchCode,
                AccountType = account.AccountType,
                Status = account.Status,
                Balance = account.Balance,
                AvailableBalance = account.AvailableBalance,
                CreditLimit = account.CreditLimit,
                DailyTransferLimit = account.DailyTransferLimit,
                IsOverdraftAllowed = account.IsOverdraftAllowed,
                InterestRate = account.InterestRate,
                OpenedAtUtc = account.OpenedAtUtc,
                ClosedAtUtc = account.ClosedAtUtc,
                LastTransactionAtUtc = account.LastTransactionAtUtc,
                CreatedAtUtc = account.CreatedAtUtc,
                UpdatedAtUtc = account.UpdatedAtUtc
            };
        }
    }
}
