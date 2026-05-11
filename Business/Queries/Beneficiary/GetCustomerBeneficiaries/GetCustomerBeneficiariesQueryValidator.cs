using FluentValidation;

namespace TransactionApi.Business.Queries.Beneficiary.GetCustomerBeneficiaries
{
    public class GetCustomerBeneficiariesQueryValidator : AbstractValidator<GetCustomerBeneficiariesQuery>
    {
        public GetCustomerBeneficiariesQueryValidator()
        {
            RuleFor(x => x.CustomerId).GreaterThan(0);
        }
    }
}
