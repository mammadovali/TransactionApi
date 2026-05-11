using FluentValidation;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Account.UpdateAccountStatus
{
    public class UpdateAccountStatusCommandValidator : AbstractValidator<UpdateAccountStatusCommand>
    {
        public UpdateAccountStatusCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Status)
                .Must(x => x is AccountStatus.Active or AccountStatus.Frozen or AccountStatus.Closed or AccountStatus.Suspended)
                .WithMessage("Account status must be Active, Frozen, Suspended, or Closed.");
        }
    }
}
