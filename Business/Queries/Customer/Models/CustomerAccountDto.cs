using TransactionApi.Enums;

namespace TransactionApi.Business.Queries.Customer.Models
{
    public class CustomerAccountDto
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Iban { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public AccountStatus Status { get; set; }
        public decimal Balance { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal DailyTransferLimit { get; set; }
        public bool IsOverdraftAllowed { get; set; }
        public decimal InterestRate { get; set; }
        public DateTime OpenedAtUtc { get; set; }
        public DateTime? ClosedAtUtc { get; set; }
        public DateTime? LastTransactionAtUtc { get; set; }
    }
}
