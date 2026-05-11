using FluentValidation;

namespace TransactionApi.Business.Queries.Transaction.GetTransactionByReference
{
    public class GetTransactionByReferenceQueryValidator : AbstractValidator<GetTransactionByReferenceQuery>
    {
        public GetTransactionByReferenceQueryValidator()
        {
            RuleFor(x => x.Reference).NotEmpty().MaximumLength(50);
        }
    }
}
