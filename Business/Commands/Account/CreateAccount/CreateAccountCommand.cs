using MediatR;
using TransactionApi.Business.Queries.Account.Models;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Account.CreateAccount
{
    public class CreateAccountCommand : IRequest<AccountDetailsDto>
    {
        public int CustomerId { get; set; }
        public string Currency { get; set; } = "AZN";
        public string BranchCode { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public decimal InitialDeposit { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal DailyTransferLimit { get; set; }
        public bool IsOverdraftAllowed { get; set; }
        public decimal InterestRate { get; set; }
    }
}
