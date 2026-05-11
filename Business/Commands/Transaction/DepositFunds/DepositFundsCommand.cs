using MediatR;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Transaction.DepositFunds
{
    public class DepositFundsCommand : IRequest<TransactionDetailsDto>
    {
        public int DestinationAccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string? Remarks { get; set; }
        public string? ExternalReference { get; set; }
        public string? CreatedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ClientIpAddress { get; set; }
        public string? DeviceId { get; set; }
        public string? CorrelationId { get; set; }
        public TransactionChannel Channel { get; set; } = TransactionChannel.Api;
        public DateTime? ValueDateUtc { get; set; }
    }
}
