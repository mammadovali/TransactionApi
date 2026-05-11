using FluentValidation;

namespace TransactionApi.Business.Commands.Beneficiary.CreateBeneficiary
{
    public class CreateBeneficiaryCommandValidator : AbstractValidator<CreateBeneficiaryCommand>
    {
        public CreateBeneficiaryCommandValidator()
        {
            RuleFor(x => x.CustomerId).GreaterThan(0);
            RuleFor(x => x.Nickname).NotEmpty().MaximumLength(100);
            RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.BankName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.BankCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.BranchCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Iban).NotEmpty().MaximumLength(34);
            RuleFor(x => x.SwiftCode).MaximumLength(20);
            RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Currency).NotEmpty().Length(3);
            RuleFor(x => x.Relationship).MaximumLength(100);
        }
    }
}
