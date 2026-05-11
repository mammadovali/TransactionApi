using MediatR;
using TransactionApi.Business.Queries.Account.Models;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Account.UpdateAccountStatus
{
    public class UpdateAccountStatusCommand : IRequest<AccountDetailsDto>
    {
        public int Id { get; set; }
        public AccountStatus Status { get; set; }
    }
}
