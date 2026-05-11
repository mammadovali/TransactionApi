namespace TransactionApi.Business.Common.Services
{
    public interface IAccountNumberGenerator
    {
        string GenerateAccountNumber();
        string GenerateIban(string countryCode, string branchCode, string accountNumber);
    }

    public class AccountNumberGenerator : IAccountNumberGenerator
    {
        public string GenerateAccountNumber()
        {
            return $"{Random.Shared.NextInt64(1000000000, 9999999999)}";
        }

        public string GenerateIban(string countryCode, string branchCode, string accountNumber)
        {
            var normalizedCountryCode = string.IsNullOrWhiteSpace(countryCode)
                ? "AZ"
                : countryCode.Trim().ToUpperInvariant()[..Math.Min(2, countryCode.Trim().Length)];

            var normalizedBranchCode = string.IsNullOrWhiteSpace(branchCode)
                ? "0001"
                : new string(branchCode.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();

            var compactBranchCode = normalizedBranchCode.Length > 4
                ? normalizedBranchCode[..4]
                : normalizedBranchCode.PadLeft(4, '0');

            return $"{normalizedCountryCode}00BANK{compactBranchCode}{accountNumber}";
        }
    }
}
