using FluentValidation;

namespace TransactionApi.Business.Commands.Transaction.TransferFunds
{
    public class TransferFundsCommandValidator : AbstractValidator<TransferFundsCommand>
    {
        public TransferFundsCommandValidator()
        {
            RuleFor(x => x.SourceAccountId).GreaterThan(0);
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.FeeAmount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.TaxAmount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Description).MaximumLength(500);
            RuleFor(x => x.Remarks).MaximumLength(1000);
            RuleFor(x => x.ExternalReference).MaximumLength(50);
            RuleFor(x => x.CreatedBy).MaximumLength(100);
            RuleFor(x => x.ApprovedBy).MaximumLength(100);
            RuleFor(x => x.ClientIpAddress).MaximumLength(64);
            RuleFor(x => x.DeviceId).MaximumLength(100);
            RuleFor(x => x.CorrelationId).MaximumLength(100);
            RuleFor(x => x)
                .Must(x => x.DestinationAccountId.HasValue ^ x.BeneficiaryId.HasValue)
                .WithMessage("Provide either a destination account or a beneficiary, but not both.");
            When(x => x.DestinationAccountId.HasValue, () =>
            {
                RuleFor(x => x.DestinationAccountId!.Value).GreaterThan(0);
            });
            When(x => x.BeneficiaryId.HasValue, () =>
            {
                RuleFor(x => x.BeneficiaryId!.Value).GreaterThan(0);
            });
        }
    }
}
