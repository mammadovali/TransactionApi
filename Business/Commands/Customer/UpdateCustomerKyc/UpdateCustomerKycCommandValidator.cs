using FluentValidation;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Customer.UpdateCustomerKyc
{
    public class UpdateCustomerKycCommandValidator : AbstractValidator<UpdateCustomerKycCommand>
    {
        public UpdateCustomerKycCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.KycStatus)
                .Must(x => x is KycStatus.Verified or KycStatus.Rejected)
                .WithMessage("KYC status must be Verified or Rejected.");
            RuleFor(x => x.ReviewedBy).MaximumLength(100);
            RuleFor(x => x.RejectionReason)
                .MaximumLength(500);
            When(x => x.KycStatus == KycStatus.Rejected, () =>
            {
                RuleFor(x => x.RejectionReason)
                    .NotEmpty()
                    .WithMessage("Rejection reason is required when KYC status is Rejected.");
            });
        }
    }
}
