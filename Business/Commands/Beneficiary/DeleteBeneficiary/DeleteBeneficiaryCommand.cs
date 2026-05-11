using MediatR;

namespace TransactionApi.Business.Commands.Beneficiary.DeleteBeneficiary
{
    public record DeleteBeneficiaryCommand(int Id) : IRequest<Unit>;
}
