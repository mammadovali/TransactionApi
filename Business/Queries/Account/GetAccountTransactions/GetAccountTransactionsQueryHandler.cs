using MediatR;
using Microsoft.EntityFrameworkCore;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Data;

namespace TransactionApi.Business.Queries.Account.GetAccountTransactions
{
    public class GetAccountTransactionsQueryHandler : IRequestHandler<GetAccountTransactionsQuery, TransactionHistoryResultDto>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetAccountTransactionsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TransactionHistoryResultDto> Handle(GetAccountTransactionsQuery request, CancellationToken cancellationToken)
        {
            var accountExists = await _dbContext.Accounts
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.AccountId, cancellationToken);

            if (!accountExists)
            {
                throw new NotFoundException($"Account with id {request.AccountId} was not found.");
            }

            var query = _dbContext.BankTransactions
                .AsNoTracking()
                .Include(x => x.SourceAccount)
                .Include(x => x.DestinationAccount)
                .Include(x => x.Beneficiary)
                .Where(x => x.SourceAccountId == request.AccountId || x.DestinationAccountId == request.AccountId);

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
