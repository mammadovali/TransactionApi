using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Account.Models;
using TransactionApi.Data;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Account.UpdateAccountStatus
{
    public class UpdateAccountStatusCommandHandler : IRequestHandler<UpdateAccountStatusCommand, AccountDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public UpdateAccountStatusCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AccountDetailsDto> Handle(UpdateAccountStatusCommand request, CancellationToken cancellationToken)
        {
            var account = await _dbContext.Accounts
                .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (account is null)
            {
                throw new NotFoundException($"Account with id {request.Id} was not found.");
            }

            if (account.Status == AccountStatus.Closed && request.Status != AccountStatus.Closed)
            {
                throw new BusinessRuleException("A closed account cannot be reactivated.");
            }

            if (request.Status == AccountStatus.Closed && account.Balance != 0)
            {
                throw new BusinessRuleException("Account balance must be zero before closing the account.");
            }

            account.Status = request.Status;
            account.UpdatedAtUtc = DateTime.UtcNow;
            account.ClosedAtUtc = request.Status == AccountStatus.Closed ? DateTime.UtcNow : null;

            await _dbContext.SaveChangesAsync(cancellationToken);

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
