using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Queries.Transaction.GetTransactionHistory
{
    public class GetTransactionHistoryQueryHandler : IRequestHandler<GetTransactionHistoryQuery, TransactionHistoryResultDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetTransactionHistoryQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TransactionHistoryResultDto> Handle(GetTransactionHistoryQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.BankTransactions
                .AsNoTracking()
                .Include(x => x.SourceAccount)
                .Include(x => x.DestinationAccount)
                .Include(x => x.Beneficiary)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Reference))
            {
                query = query.Where(x => x.TransactionReference.Contains(request.Reference));
            }

            if (request.AccountId.HasValue)
            {
                query = query.Where(x => x.SourceAccountId == request.AccountId.Value || x.DestinationAccountId == request.AccountId.Value);
            }

            if (request.CustomerId.HasValue)
            {
                query = query.Where(x =>
                    (x.SourceAccount != null && x.SourceAccount.CustomerId == request.CustomerId.Value) ||
                    (x.DestinationAccount != null && x.DestinationAccount.CustomerId == request.CustomerId.Value) ||
                    (x.Beneficiary != null && x.Beneficiary.CustomerId == request.CustomerId.Value));
            }

            if (request.Status.HasValue)
            {
                query = query.Where(x => x.TransactionStatus == request.Status.Value);
            }

            if (request.Type.HasValue)
            {
                query = query.Where(x => x.TransactionType == request.Type.Value);
            }

            if (request.FromUtc.HasValue)
            {
                query = query.Where(x => x.InitiatedAtUtc >= request.FromUtc.Value);
            }

            if (request.ToUtc.HasValue)
            {
                query = query.Where(x => x.InitiatedAtUtc <= request.ToUtc.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.InitiatedAtUtc)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new TransactionHistoryItemDto
                {
                    TransactionReference = x.TransactionReference,
                    TransactionType = x.TransactionType,
                    TransactionStatus = x.TransactionStatus,
                    Channel = x.Channel,
                    Amount = x.Amount,
                    FeeAmount = x.FeeAmount,
                    TaxAmount = x.TaxAmount,
                    SourceCurrency = x.SourceCurrency,
                    DestinationCurrency = x.DestinationCurrency,
                    SourceAccountId = x.SourceAccountId,
                    SourceAccountNumber = x.SourceAccount != null ? x.SourceAccount.AccountNumber : null,
                    DestinationAccountId = x.DestinationAccountId,
                    DestinationAccountNumber = x.DestinationAccount != null ? x.DestinationAccount.AccountNumber : null,
                    BeneficiaryId = x.BeneficiaryId,
                    BeneficiaryName = x.Beneficiary != null ? x.Beneficiary.BeneficiaryName : null,
                    Description = x.Description,
                    InitiatedAtUtc = x.InitiatedAtUtc,
                    ProcessedAtUtc = x.ProcessedAtUtc,
                    CreatedBy = x.CreatedBy
                })
                .ToListAsync(cancellationToken);

            return new TransactionHistoryResultDto
            {
                TotalCount = totalCount,
                Items = items
            };
        }
    }
}
