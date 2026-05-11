using TransactionApi.Enums;

namespace TransactionApi.Entities
{
    public class BankTransaction : BaseEntity
    {
        public string TransactionReference { get; set; } = string.Empty;
        public string? ExternalReference { get; set; }
        public int? SourceAccountId { get; set; }
        public int? DestinationAccountId { get; set; }
        public int? BeneficiaryId { get; set; }
        public TransactionType TransactionType { get; set; }
        public TransactionStatus TransactionStatus { get; set; } = TransactionStatus.Pending;
        public TransactionChannel Channel { get; set; } = TransactionChannel.Api;
        public decimal Amount { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string SourceCurrency { get; set; } = "AZN";
        public string DestinationCurrency { get; set; } = "AZN";
        public decimal? SourceBalanceBefore { get; set; }
        public decimal? SourceBalanceAfter { get; set; }
        public decimal? DestinationBalanceBefore { get; set; }
        public decimal? DestinationBalanceAfter { get; set; }
        public string? Description { get; set; }
        public string? Remarks { get; set; }
        public string? FailureReason { get; set; }
        public DateTime InitiatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAtUtc { get; set; }
        public DateTime? ApprovedAtUtc { get; set; }
        public DateTime ValueDateUtc { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ClientIpAddress { get; set; }
        public string? DeviceId { get; set; }
        public string? CorrelationId { get; set; }

        public Account? SourceAccount { get; set; }
        public Account? DestinationAccount { get; set; }
        public Beneficiary? Beneficiary { get; set; }
    }
}
