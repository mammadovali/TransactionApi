using FluentValidation;

namespace TransactionApi.Business.Queries.Transaction.GetTransactionHistory
{
    public class GetTransactionHistoryQueryValidator : AbstractValidator<GetTransactionHistoryQuery>
    {
        public GetTransactionHistoryQueryValidator()
        {
            RuleFor(x => x.Reference).MaximumLength(50);
            RuleFor(x => x.AccountId).GreaterThan(0).When(x => x.AccountId.HasValue);
            RuleFor(x => x.CustomerId).GreaterThan(0).When(x => x.CustomerId.HasValue);
            RuleFor(x => x.PageNumber).GreaterThan(0);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 200);
            RuleFor(x => x)
                .Must(x => !x.FromUtc.HasValue || !x.ToUtc.HasValue || x.FromUtc <= x.ToUtc)
                .WithMessage("'FromUtc' must be less than or equal to 'ToUtc'.");
        }
    }
}
