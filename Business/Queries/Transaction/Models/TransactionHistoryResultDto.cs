namespace TransactionApi.Business.Queries.Transaction.Models
{
    public class TransactionHistoryResultDto
    {
        public int TotalCount { get; set; }
        public IReadOnlyCollection<TransactionHistoryItemDto> Items { get; set; } = Array.Empty<TransactionHistoryItemDto>();
    }
}
