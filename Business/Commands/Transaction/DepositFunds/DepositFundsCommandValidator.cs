using FluentValidation;

namespace TransactionApi.Business.Commands.Transaction.DepositFunds
{
    public class DepositFundsCommandValidator : AbstractValidator<DepositFundsCommand>
    {
        public DepositFundsCommandValidator()
        {
            RuleFor(x => x.DestinationAccountId).GreaterThan(0);
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Description).MaximumLength(500);
            RuleFor(x => x.Remarks).MaximumLength(1000);
            RuleFor(x => x.ExternalReference).MaximumLength(50);
            RuleFor(x => x.CreatedBy).MaximumLength(100);
            RuleFor(x => x.ApprovedBy).MaximumLength(100);
            RuleFor(x => x.ClientIpAddress).MaximumLength(64);
            RuleFor(x => x.DeviceId).MaximumLength(100);
            RuleFor(x => x.CorrelationId).MaximumLength(100);
        }
    }
}
