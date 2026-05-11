using MediatR;
using TransactionApi.Business.Queries.Transaction.Models;

namespace TransactionApi.Business.Queries.Transaction.GetTransactionByReference
{
    public record GetTransactionByReferenceQuery(string Reference) : IRequest<TransactionDetailsDto>;
}
