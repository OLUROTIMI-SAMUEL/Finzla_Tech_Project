using Microsoft.EntityFrameworkCore;

namespace Finzla_Tech_Project.Models
{
    public class DerivedRecord
    {


        public int Id { get; set; }

        public int TransactionId { get; set; }

        [Precision(18, 4)]
        public decimal FeeAmount { get; set; }              // Derived: 1.5% of Amount

        public string RiskFlag { get; set; } = "Low";

        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;

        public Transaction? Transaction { get; set; }

    }
}
