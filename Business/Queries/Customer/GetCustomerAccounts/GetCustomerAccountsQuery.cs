using MediatR;
using TransactionApi.Business.Queries.Customer.Models;

namespace TransactionApi.Business.Queries.Customer.GetCustomerAccounts
{
    public record GetCustomerAccountsQuery(int CustomerId) : IRequest<IReadOnlyCollection<CustomerAccountDto>>;
}
