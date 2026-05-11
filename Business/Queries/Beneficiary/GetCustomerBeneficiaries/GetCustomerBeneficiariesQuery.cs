using MediatR;
using TransactionApi.Business.Queries.Beneficiary.Models;

namespace TransactionApi.Business.Queries.Beneficiary.GetCustomerBeneficiaries
{
    public record GetCustomerBeneficiariesQuery(int CustomerId) : IRequest<IReadOnlyCollection<BeneficiaryDto>>;
}
