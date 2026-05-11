using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Beneficiary.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Queries.Beneficiary.GetCustomerBeneficiaries
{
    public class GetCustomerBeneficiariesQueryHandler : IRequestHandler<GetCustomerBeneficiariesQuery, IReadOnlyCollection<BeneficiaryDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetCustomerBeneficiariesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<BeneficiaryDto>> Handle(GetCustomerBeneficiariesQuery request, CancellationToken cancellationToken)
        {
            var customerExists = await _dbContext.Customers
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.CustomerId, cancellationToken);

            if (!customerExists)
            {
                throw new NotFoundException($"Customer with id {request.CustomerId} was not found.");
            }

            return await _dbContext.Beneficiaries
                .AsNoTracking()
                .Where(x => x.CustomerId == request.CustomerId)
                .OrderBy(x => x.BeneficiaryName)
                .Select(x => new BeneficiaryDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    Nickname = x.Nickname,
                    BeneficiaryName = x.BeneficiaryName,
                    BankName = x.BankName,
                    BankCode = x.BankCode,
                    BranchCode = x.BranchCode,
                    AccountNumber = x.AccountNumber,
                    Iban = x.Iban,
                    SwiftCode = x.SwiftCode,
                    Country = x.Country,
                    Currency = x.Currency,
                    Relationship = x.Relationship,
                    IsTrusted = x.IsTrusted,
                    IsActive = x.IsActive,
                    CreatedAtUtc = x.CreatedAtUtc,
                    UpdatedAtUtc = x.UpdatedAtUtc
                })
                .ToListAsync(cancellationToken);
        }
    }
}
