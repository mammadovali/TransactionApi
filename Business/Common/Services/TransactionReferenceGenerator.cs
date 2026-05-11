namespace TransactionApi.Business.Common.Services
{
    public interface ITransactionReferenceGenerator
    {
        string Generate();
    }

    public class TransactionReferenceGenerator : ITransactionReferenceGenerator
    {
        public string Generate()
        {
            return $"TXN-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Random.Shared.Next(1000, 9999)}";
        }
    }
}
