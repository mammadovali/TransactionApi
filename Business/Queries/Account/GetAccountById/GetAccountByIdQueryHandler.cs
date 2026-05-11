using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Account.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Queries.Account.GetAccountById
{
    public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, AccountDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetAccountByIdQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AccountDetailsDto> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var account = await _dbContext.Accounts
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new AccountDetailsDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    AccountNumber = x.AccountNumber,
                    Iban = x.Iban,
                    Currency = x.Currency,
                    BranchCode = x.BranchCode,
                    AccountType = x.AccountType,
                    Status = x.Status,
                    Balance = x.Balance,
                    AvailableBalance = x.AvailableBalance,
                    CreditLimit = x.CreditLimit,
                    DailyTransferLimit = x.DailyTransferLimit,
                    IsOverdraftAllowed = x.IsOverdraftAllowed,
                    InterestRate = x.InterestRate,
                    OpenedAtUtc = x.OpenedAtUtc,
                    ClosedAtUtc = x.ClosedAtUtc,
                    LastTransactionAtUtc = x.LastTransactionAtUtc,
                    CreatedAtUtc = x.CreatedAtUtc,
                    UpdatedAtUtc = x.UpdatedAtUtc
                })
                .SingleOrDefaultAsync(cancellationToken);

            return account ?? throw new NotFoundException($"Account with id {request.Id} was not found.");
        }
    }
}
