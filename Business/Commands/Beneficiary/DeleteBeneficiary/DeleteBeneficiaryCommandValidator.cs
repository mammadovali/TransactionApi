using FluentValidation;

namespace TransactionApi.Business.Commands.Beneficiary.DeleteBeneficiary
{
    public class DeleteBeneficiaryCommandValidator : AbstractValidator<DeleteBeneficiaryCommand>
    {
        public DeleteBeneficiaryCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
