using TransactionApi.Enums;

namespace TransactionApi.Entities
{
    public class Account : BaseEntity
    {
        public int CustomerId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Iban { get; set; } = string.Empty;
        public string Currency { get; set; } = "AZN";
        public string BranchCode { get; set; } = string.Empty;
        public AccountType AccountType { get; set; } = AccountType.Checking;
        public AccountStatus Status { get; set; } = AccountStatus.PendingActivation;
        public decimal Balance { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal DailyTransferLimit { get; set; }
        public bool IsOverdraftAllowed { get; set; }
        public decimal InterestRate { get; set; }
        public DateTime OpenedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedAtUtc { get; set; }
        public DateTime? LastTransactionAtUtc { get; set; }

        public Customer? Customer { get; set; }
        public ICollection<BankTransaction> OutgoingTransactions { get; set; } = new List<BankTransaction>();
        public ICollection<BankTransaction> IncomingTransactions { get; set; } = new List<BankTransaction>();
    }
}
