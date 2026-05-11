using TransactionApi.Enums;

namespace TransactionApi.Business.Queries.Transaction.Models
{
    public class TransactionHistoryItemDto
    {
        public string TransactionReference { get; set; } = string.Empty;
        public TransactionType TransactionType { get; set; }
        public TransactionStatus TransactionStatus { get; set; }
        public TransactionChannel Channel { get; set; }
        public decimal Amount { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public string SourceCurrency { get; set; } = string.Empty;
        public string DestinationCurrency { get; set; } = string.Empty;
        public int? SourceAccountId { get; set; }
        public string? SourceAccountNumber { get; set; }
        public int? DestinationAccountId { get; set; }
        public string? DestinationAccountNumber { get; set; }
        public int? BeneficiaryId { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? Description { get; set; }
        public DateTime InitiatedAtUtc { get; set; }
        public DateTime? ProcessedAtUtc { get; set; }
        public string? CreatedBy { get; set; }
    }
}
