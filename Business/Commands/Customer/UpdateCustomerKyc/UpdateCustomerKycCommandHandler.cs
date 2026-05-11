using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Customer.Models;
using TransactionApi.Data;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Customer.UpdateCustomerKyc
{
    public class UpdateCustomerKycCommandHandler : IRequestHandler<UpdateCustomerKycCommand, CustomerDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public UpdateCustomerKycCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CustomerDetailsDto> Handle(UpdateCustomerKycCommand request, CancellationToken cancellationToken)
        {
            if (request.KycStatus is not KycStatus.Verified and not KycStatus.Rejected)
            {
                throw new ArgumentException("KYC status can only be updated to Verified or Rejected.");
            }

            var customer = await _dbContext.Customers
                .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (customer is null)
            {
                throw new NotFoundException($"Customer with id {request.Id} was not found.");
            }

            customer.KycStatus = request.KycStatus;
            customer.KycReviewedAtUtc = DateTime.UtcNow;
            customer.KycReviewedBy = string.IsNullOrWhiteSpace(request.ReviewedBy)
                ? "System"
                : request.ReviewedBy.Trim();
            customer.KycRejectionReason = request.KycStatus == KycStatus.Rejected
                ? request.RejectionReason?.Trim()
                : null;
            customer.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new CustomerDetailsDto
            {
                Id = customer.Id,
                CustomerNumber = customer.CustomerNumber,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                MiddleName = customer.MiddleName,
                DateOfBirth = customer.DateOfBirth,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                NationalIdNumber = customer.NationalIdNumber,
                TaxNumber = customer.TaxNumber,
                StreetAddress = customer.StreetAddress,
                City = customer.City,
                State = customer.State,
                Country = customer.Country,
                PostalCode = customer.PostalCode,
                Occupation = customer.Occupation,
                KycStatus = customer.KycStatus,
                KycReviewedAtUtc = customer.KycReviewedAtUtc,
                KycReviewedBy = customer.KycReviewedBy,
                KycRejectionReason = customer.KycRejectionReason,
                RiskLevel = customer.RiskLevel,
                IsActive = customer.IsActive,
                CreatedAtUtc = customer.CreatedAtUtc,
                UpdatedAtUtc = customer.UpdatedAtUtc
            };
        }
    }
}
