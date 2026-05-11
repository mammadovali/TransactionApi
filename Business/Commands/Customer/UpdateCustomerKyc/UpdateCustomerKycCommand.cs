using MediatR;
using TransactionApi.Business.Queries.Customer.Models;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Customer.UpdateCustomerKyc
{
    public class UpdateCustomerKycCommand : IRequest<CustomerDetailsDto>
    {
        public int Id { get; set; }
        public KycStatus KycStatus { get; set; }
        public string? ReviewedBy { get; set; }
        public string? RejectionReason { get; set; }
    }
}
