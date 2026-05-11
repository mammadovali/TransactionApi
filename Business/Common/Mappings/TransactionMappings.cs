using TransactionApi.Business.Queries.Transaction.Models;
using TransactionApi.Entities;

namespace TransactionApi.Business.Common.Mappings
{
    public static class TransactionMappings
    {
        public static TransactionDetailsDto ToDetailsDto(this BankTransaction transaction)
        {
            return new TransactionDetailsDto
            {
                Id = transaction.Id,
                TransactionReference = transaction.TransactionReference,
                ExternalReference = transaction.ExternalReference,
                TransactionType = transaction.TransactionType,
                TransactionStatus = transaction.TransactionStatus,
                Channel = transaction.Channel,
                Amount = transaction.Amount,
                FeeAmount = transaction.FeeAmount,
                TaxAmount = transaction.TaxAmount,
                TotalImpactAmount = transaction.Amount + transaction.FeeAmount + transaction.TaxAmount,
                ExchangeRate = transaction.ExchangeRate,
                SourceCurrency = transaction.SourceCurrency,
                DestinationCurrency = transaction.DestinationCurrency,
                SourceAccountId = transaction.SourceAccountId,
                SourceAccountNumber = transaction.SourceAccount?.AccountNumber,
                DestinationAccountId = transaction.DestinationAccountId,
                DestinationAccountNumber = transaction.DestinationAccount?.AccountNumber,
                BeneficiaryId = transaction.BeneficiaryId,
                BeneficiaryName = transaction.Beneficiary?.BeneficiaryName,
                BeneficiaryBankName = transaction.Beneficiary?.BankName,
                SourceBalanceBefore = transaction.SourceBalanceBefore,
                SourceBalanceAfter = transaction.SourceBalanceAfter,
                DestinationBalanceBefore = transaction.DestinationBalanceBefore,
                DestinationBalanceAfter = transaction.DestinationBalanceAfter,
                Description = transaction.Description,
                Remarks = transaction.Remarks,
                FailureReason = transaction.FailureReason,
                InitiatedAtUtc = transaction.InitiatedAtUtc,
                ProcessedAtUtc = transaction.ProcessedAtUtc,
                ApprovedAtUtc = transaction.ApprovedAtUtc,
                ValueDateUtc = transaction.ValueDateUtc,
                CreatedBy = transaction.CreatedBy,
                ApprovedBy = transaction.ApprovedBy,
                ClientIpAddress = transaction.ClientIpAddress,
                DeviceId = transaction.DeviceId,
                CorrelationId = transaction.CorrelationId,
                CreatedAtUtc = transaction.CreatedAtUtc,
                UpdatedAtUtc = transaction.UpdatedAtUtc
            };
        }
    }
}
