using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Finzla_Tech_Project.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public string ExternalTransactionId { get; set; } = string.Empty; // Idempotency key

        [Required]
        public string Currency { get; set; } = string.Empty;

        [Required]
        [Precision(18, 4)]
        public decimal Amount { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public DerivedRecord? DerivedRecord { get; set; }

    }
}
