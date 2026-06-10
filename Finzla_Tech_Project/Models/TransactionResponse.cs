namespace Finzla_Tech_Project.Models
{
    public class TransactionResponse
    {
        public string ExternalTransactionId { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal FeeAmount { get; set; }
        public string RiskFlag { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
        public string Status { get; set; } = string.Empty; // "Created" or "Duplicate"

    }
}
