using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Beneficiary.Models;
using TransactionApi.Data;
using TransactionApi.Entities;

namespace TransactionApi.Business.Commands.Beneficiary.CreateBeneficiary
{
    public class CreateBeneficiaryCommandHandler : IRequestHandler<CreateBeneficiaryCommand, BeneficiaryDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public CreateBeneficiaryCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BeneficiaryDto> Handle(CreateBeneficiaryCommand request, CancellationToken cancellationToken)
        {
            var customer = await _dbContext.Customers
                .SingleOrDefaultAsync(x => x.Id == request.CustomerId, cancellationToken);

            if (customer is null)
            {
                throw new NotFoundException($"Customer with id {request.CustomerId} was not found.");
            }

            if (!customer.IsActive)
            {
                throw new BusinessRuleException("Beneficiaries cannot be created for an inactive customer.");
            }

            var normalizedAccountNumber = request.AccountNumber.Trim();
            var normalizedIban = request.Iban.Trim().ToUpperInvariant();

            var exists = await _dbContext.Beneficiaries.AnyAsync(
                x => x.CustomerId == request.CustomerId &&
                     (x.AccountNumber == normalizedAccountNumber || x.Iban == normalizedIban),
                cancellationToken);

            if (exists)
            {
                throw new ConflictException("A beneficiary with the same account number or IBAN already exists for this customer.");
            }

            var beneficiary = new Entities.Beneficiary
            {
                CustomerId = request.CustomerId,
                Nickname = request.Nickname.Trim(),
                BeneficiaryName = request.BeneficiaryName.Trim(),
                BankName = request.BankName.Trim(),
                BankCode = request.BankCode.Trim().ToUpperInvariant(),
                BranchCode = request.BranchCode.Trim().ToUpperInvariant(),
                AccountNumber = normalizedAccountNumber,
                Iban = normalizedIban,
                SwiftCode = request.SwiftCode?.Trim().ToUpperInvariant(),
                Country = request.Country.Trim(),
                Currency = request.Currency.Trim().ToUpperInvariant(),
                Relationship = request.Relationship?.Trim(),
                IsTrusted = request.IsTrusted,
                IsActive = true
            };

            _dbContext.Beneficiaries.Add(beneficiary);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Map(beneficiary);
        }

        private static BeneficiaryDto Map(Entities.Beneficiary beneficiary)
        {
            return new BeneficiaryDto
            {
                Id = beneficiary.Id,
                CustomerId = beneficiary.CustomerId,
                Nickname = beneficiary.Nickname,
                BeneficiaryName = beneficiary.BeneficiaryName,
                BankName = beneficiary.BankName,
                BankCode = beneficiary.BankCode,
                BranchCode = beneficiary.BranchCode,
                AccountNumber = beneficiary.AccountNumber,
                Iban = beneficiary.Iban,
                SwiftCode = beneficiary.SwiftCode,
                Country = beneficiary.Country,
                Currency = beneficiary.Currency,
                Relationship = beneficiary.Relationship,
                IsTrusted = beneficiary.IsTrusted,
                IsActive = beneficiary.IsActive,
                CreatedAtUtc = beneficiary.CreatedAtUtc,
                UpdatedAtUtc = beneficiary.UpdatedAtUtc
            };
        }
    }
}
