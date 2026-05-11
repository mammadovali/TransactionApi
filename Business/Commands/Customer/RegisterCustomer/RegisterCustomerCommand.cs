using MediatR;
using TransactionApi.Business.Queries.Customer.Models;

namespace TransactionApi.Business.Commands.Customer.RegisterCustomer
{
    public class RegisterCustomerCommand : IRequest<CustomerDetailsDto>
    {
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
    }
}
