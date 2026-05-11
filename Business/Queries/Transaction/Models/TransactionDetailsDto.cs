using TransactionApi.Enums;

namespace TransactionApi.Business.Queries.Transaction.Models
{
    public class TransactionDetailsDto
    {
        public int Id { get; set; }
        public string TransactionReference { get; set; } = string.Empty;
        public string? ExternalReference { get; set; }
        public TransactionType TransactionType { get; set; }
        public TransactionStatus TransactionStatus { get; set; }
        public TransactionChannel Channel { get; set; }
        public decimal Amount { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalImpactAmount { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string SourceCurrency { get; set; } = string.Empty;
        public string DestinationCurrency { get; set; } = string.Empty;
        public int? SourceAccountId { get; set; }
        public string? SourceAccountNumber { get; set; }
        public int? DestinationAccountId { get; set; }
        public string? DestinationAccountNumber { get; set; }
        public int? BeneficiaryId { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? BeneficiaryBankName { get; set; }
        public decimal? SourceBalanceBefore { get; set; }
        public decimal? SourceBalanceAfter { get; set; }
        public decimal? DestinationBalanceBefore { get; set; }
        public decimal? DestinationBalanceAfter { get; set; }
        public string? Description { get; set; }
        public string? Remarks { get; set; }
        public string? FailureReason { get; set; }
        public DateTime InitiatedAtUtc { get; set; }
        public DateTime? ProcessedAtUtc { get; set; }
        public DateTime? ApprovedAtUtc { get; set; }
        public DateTime ValueDateUtc { get; set; }
        public string? CreatedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ClientIpAddress { get; set; }
        public string? DeviceId { get; set; }
        public string? CorrelationId { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
    }
}
