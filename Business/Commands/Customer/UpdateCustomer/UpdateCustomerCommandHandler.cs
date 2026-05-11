using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Customer.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Commands.Customer.UpdateCustomer
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, CustomerDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public UpdateCustomerCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CustomerDetailsDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _dbContext.Customers
                .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (customer is null)
            {
                throw new NotFoundException($"Customer with id {request.Id} was not found.");
            }

            var normalizedEmail = request.Email.Trim();
            var normalizedPhoneNumber = request.PhoneNumber.Trim();

            if (await _dbContext.Customers.AnyAsync(x => x.Email == normalizedEmail && x.Id != request.Id, cancellationToken))
            {
                throw new ConflictException("A customer with the same email already exists.");
            }

            if (await _dbContext.Customers.AnyAsync(x => x.PhoneNumber == normalizedPhoneNumber && x.Id != request.Id, cancellationToken))
            {
                throw new ConflictException("A customer with the same phone number already exists.");
            }

            customer.FirstName = request.FirstName.Trim();
            customer.LastName = request.LastName.Trim();
            customer.MiddleName = request.MiddleName?.Trim();
            customer.Email = normalizedEmail;
            customer.PhoneNumber = normalizedPhoneNumber;
            customer.StreetAddress = request.StreetAddress.Trim();
            customer.City = request.City.Trim();
            customer.State = request.State.Trim();
            customer.Country = request.Country.Trim();
            customer.PostalCode = request.PostalCode.Trim();
            customer.Occupation = request.Occupation?.Trim();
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
