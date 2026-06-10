using System.ComponentModel.DataAnnotations;

namespace Finzla_Tech_Project.Models
{
    public class TransactionRequest
    {
        [Required]
        public string ExternalTransactionId { get; set; } = string.Empty;

        [Required]
        public string Currency { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }

        public string? Description { get; set; }



    }
}
