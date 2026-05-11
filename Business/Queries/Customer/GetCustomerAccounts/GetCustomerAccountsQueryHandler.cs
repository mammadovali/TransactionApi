using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Customer.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Queries.Customer.GetCustomerAccounts
{
    public class GetCustomerAccountsQueryHandler : IRequestHandler<GetCustomerAccountsQuery, IReadOnlyCollection<CustomerAccountDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetCustomerAccountsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<CustomerAccountDto>> Handle(GetCustomerAccountsQuery request, CancellationToken cancellationToken)
        {
            var customerExists = await _dbContext.Customers
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.CustomerId, cancellationToken);

            if (!customerExists)
            {
                throw new NotFoundException($"Customer with id {request.CustomerId} was not found.");
            }

            return await _dbContext.Accounts
                .AsNoTracking()
                .Where(x => x.CustomerId == request.CustomerId)
                .OrderBy(x => x.Id)
                .Select(x => new CustomerAccountDto
                {
                    Id = x.Id,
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
                    LastTransactionAtUtc = x.LastTransactionAtUtc
                })
                .ToListAsync(cancellationToken);
        }
    }
}
