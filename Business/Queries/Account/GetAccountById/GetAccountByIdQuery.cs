using MediatR;
using TransactionApi.Business.Queries.Account.Models;

namespace TransactionApi.Business.Queries.Account.GetAccountById
{
    public record GetAccountByIdQuery(int Id) : IRequest<AccountDetailsDto>;
}
