using MediatR;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Enums;

namespace TransactionApi.Business.Queries.Transaction.GetTransactionHistory
{
    public class GetTransactionHistoryQuery : IRequest<TransactionHistoryResultDto>
    {
        public string? Reference { get; set; }
        public int? AccountId { get; set; }
        public int? CustomerId { get; set; }
        public TransactionStatus? Status { get; set; }
        public TransactionType? Type { get; set; }
        public DateTime? FromUtc { get; set; }
        public DateTime? ToUtc { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
