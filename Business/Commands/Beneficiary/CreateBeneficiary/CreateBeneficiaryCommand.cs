using MediatR;
using TransactionApi.Business.Queries.Beneficiary.Models;

namespace TransactionApi.Business.Commands.Beneficiary.CreateBeneficiary
{
    public class CreateBeneficiaryCommand : IRequest<BeneficiaryDto>
    {
        public int CustomerId { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string BeneficiaryName { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string BankCode { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string Iban { get; set; } = string.Empty;
        public string? SwiftCode { get; set; }
        public string Country { get; set; } = string.Empty;
        public string Currency { get; set; } = "AZN";
        public string? Relationship { get; set; }
        public bool IsTrusted { get; set; }
    }
}
