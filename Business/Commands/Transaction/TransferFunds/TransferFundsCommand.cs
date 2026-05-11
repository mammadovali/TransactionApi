using MediatR;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Transaction.TransferFunds
{
    public class TransferFundsCommand : IRequest<TransactionDetailsDto>
    {
        public int SourceAccountId { get; set; }
        public int? DestinationAccountId { get; set; }
        public int? BeneficiaryId { get; set; }
        public decimal Amount { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public string? Description { get; set; }
        public string? Remarks { get; set; }
        public TransactionChannel Channel { get; set; } = TransactionChannel.Api;
        public string? ExternalReference { get; set; }
        public string? CreatedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ClientIpAddress { get; set; }
        public string? DeviceId { get; set; }
        public string? CorrelationId { get; set; }
        public DateTime? ValueDateUtc { get; set; }
    }
}
