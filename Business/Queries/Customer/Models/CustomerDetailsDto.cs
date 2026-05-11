using TransactionApi.Enums;

namespace TransactionApi.Business.Queries.Customer.Models
{
    public class CustomerDetailsDto
    {
        public int Id { get; set; }
        public string CustomerNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string NationalIdNumber { get; set; } = string.Empty;
        public string? TaxNumber { get; set; }
        public string StreetAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string? Occupation { get; set; }
        public KycStatus KycStatus { get; set; }
        public DateTime? KycReviewedAtUtc { get; set; }
        public string? KycReviewedBy { get; set; }
        public string? KycRejectionReason { get; set; }
        public RiskLevel RiskLevel { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
    }
}
