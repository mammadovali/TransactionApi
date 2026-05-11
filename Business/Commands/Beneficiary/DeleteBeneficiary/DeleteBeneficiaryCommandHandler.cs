using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Data;

namespace TransactionApi.Business.Commands.Beneficiary.DeleteBeneficiary
{
    public class DeleteBeneficiaryCommandHandler : IRequestHandler<DeleteBeneficiaryCommand, Unit>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteBeneficiaryCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Unit> Handle(DeleteBeneficiaryCommand request, CancellationToken cancellationToken)
        {
            var beneficiary = await _dbContext.Beneficiaries
                .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (beneficiary is null)
            {
                throw new NotFoundException($"Beneficiary with id {request.Id} was not found.");
            }

            _dbContext.Beneficiaries.Remove(beneficiary);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
