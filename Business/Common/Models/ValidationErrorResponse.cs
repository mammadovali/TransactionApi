namespace TransactionApi.Business.Common.Models
{
    public class ValidationErrorResponse
    {
        public string Message { get; set; } = "Validation failed.";
        public IReadOnlyDictionary<string, string[]> Errors { get; set; } = new Dictionary<string, string[]>();
    }
}
