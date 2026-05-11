using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Customer.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Queries.Customer.GetCustomerById
{
    public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetCustomerByIdQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CustomerDetailsDto> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var customer = await _dbContext.Customers
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new CustomerDetailsDto
                {
                    Id = x.Id,
                    CustomerNumber = x.CustomerNumber,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    MiddleName = x.MiddleName,
                    DateOfBirth = x.DateOfBirth,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    NationalIdNumber = x.NationalIdNumber,
                    TaxNumber = x.TaxNumber,
                    StreetAddress = x.StreetAddress,
                    City = x.City,
                    State = x.State,
                    Country = x.Country,
                    PostalCode = x.PostalCode,
                    Occupation = x.Occupation,
                    KycStatus = x.KycStatus,
                    KycReviewedAtUtc = x.KycReviewedAtUtc,
                    KycReviewedBy = x.KycReviewedBy,
                    KycRejectionReason = x.KycRejectionReason,
                    RiskLevel = x.RiskLevel,
                    IsActive = x.IsActive,
                    CreatedAtUtc = x.CreatedAtUtc,
                    UpdatedAtUtc = x.UpdatedAtUtc
                })
                .SingleOrDefaultAsync(cancellationToken);

            return customer ?? throw new NotFoundException($"Customer with id {request.Id} was not found.");
        }
    }
}
