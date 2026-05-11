using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Common.Mappings;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Queries.Transaction.GetTransactionByReference
{
    public class GetTransactionByReferenceQueryHandler : IRequestHandler<GetTransactionByReferenceQuery, TransactionDetailsDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetTransactionByReferenceQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TransactionDetailsDto> Handle(GetTransactionByReferenceQuery request, CancellationToken cancellationToken)
        {
            var transaction = await _dbContext.BankTransactions
                .AsNoTracking()
                .Include(x => x.SourceAccount)
                .Include(x => x.DestinationAccount)
                .Include(x => x.Beneficiary)
                .SingleOrDefaultAsync(x => x.TransactionReference == request.Reference, cancellationToken);

            if (transaction is null)
            {
                throw new NotFoundException($"Transaction with reference '{request.Reference}' was not found.");
            }

            return transaction.ToDetailsDto();
        }
    }
}
