using MediatR;
using TransactionApi.Business.Queries.Customer.Models;

namespace TransactionApi.Business.Queries.Customer.GetCustomerById
{
    public record GetCustomerByIdQuery(int Id) : IRequest<CustomerDetailsDto>;
}
