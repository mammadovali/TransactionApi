using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Customer.Models;
using TransactionApi.Data;
using TransactionApi.Entities;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Customer.RegisterCustomer
{
    public class RegisterCustomerCommandHandler : IRequestHandler<RegisterCustomerCommand, CustomerDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public RegisterCustomerCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CustomerDetailsDto> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
        {
            await EnsureUniqueCustomerFieldsAsync(
                request.Email,
                request.PhoneNumber,
                request.NationalIdNumber,
                null,
                cancellationToken);

            var customer = new Entities.Customer
            {
                CustomerNumber = GenerateCustomerNumber(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                MiddleName = request.MiddleName?.Trim(),
                DateOfBirth = request.DateOfBirth,
                Email = request.Email.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                NationalIdNumber = request.NationalIdNumber.Trim(),
                TaxNumber = request.TaxNumber?.Trim(),
                StreetAddress = request.StreetAddress.Trim(),
                City = request.City.Trim(),
                State = request.State.Trim(),
                Country = request.Country.Trim(),
                PostalCode = request.PostalCode.Trim(),
                Occupation = request.Occupation?.Trim(),
                KycStatus = KycStatus.Pending,
                RiskLevel = RiskLevel.Low,
                IsActive = true
            };

            _dbContext.Customers.Add(customer);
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

        private async Task EnsureUniqueCustomerFieldsAsync(
            string email,
            string phoneNumber,
            string nationalIdNumber,
            int? excludedCustomerId,
            CancellationToken cancellationToken)
        {
            var normalizedEmail = email.Trim();
            var normalizedPhoneNumber = phoneNumber.Trim();
            var normalizedNationalIdNumber = nationalIdNumber.Trim();

            if (await _dbContext.Customers.AnyAsync(
                    x => x.Email == normalizedEmail && (!excludedCustomerId.HasValue || x.Id != excludedCustomerId.Value),
                    cancellationToken))
            {
                throw new ConflictException("A customer with the same email already exists.");
            }

            if (await _dbContext.Customers.AnyAsync(
                    x => x.PhoneNumber == normalizedPhoneNumber && (!excludedCustomerId.HasValue || x.Id != excludedCustomerId.Value),
                    cancellationToken))
            {
                throw new ConflictException("A customer with the same phone number already exists.");
            }

            if (await _dbContext.Customers.AnyAsync(
                    x => x.NationalIdNumber == normalizedNationalIdNumber && (!excludedCustomerId.HasValue || x.Id != excludedCustomerId.Value),
                    cancellationToken))
            {
                throw new ConflictException("A customer with the same national ID number already exists.");
            }
        }

        private static string GenerateCustomerNumber()
        {
            return $"CUS{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
        }
    }
}
