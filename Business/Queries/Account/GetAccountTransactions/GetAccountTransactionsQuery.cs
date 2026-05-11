using MediatR;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Enums;

namespace TransactionApi.Business.Queries.Account.GetAccountTransactions
{
    public class GetAccountTransactionsQuery : IRequest<TransactionHistoryResultDto>
    {
        public int AccountId { get; set; }
        public TransactionStatus? Status { get; set; }
        public TransactionType? Type { get; set; }
        public DateTime? FromUtc { get; set; }
        public DateTime? ToUtc { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
