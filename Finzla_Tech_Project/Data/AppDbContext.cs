//using Finzla_Tech_Project.Models;
//using Microsoft.EntityFrameworkCore;
//using System.Collections.Generic;
//using System.Reflection.Emit;

//namespace Finzla_Tech_Project.Data
//{
//    public class AppDbContext : DbContext
//    {

//        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

//        public DbSet<Transaction> Transactions => Set<Transaction>();
//        public DbSet<DerivedRecord> DerivedRecords => Set<DerivedRecord>();

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            // Unique constraint on ExternalTransactionId — this enforces idempotency at DB level
//            modelBuilder.Entity<Transaction>()
//                .HasIndex(t => t.ExternalTransactionId)
//                .IsUnique();

//            // One Transaction → One DerivedRecord
//            modelBuilder.Entity<DerivedRecord>()
//                .HasOne(d => d.Transaction)
//                .WithOne(t => t.DerivedRecord)
//                .HasForeignKey<DerivedRecord>(d => d.TransactionId);

//        }

//    }
//}


using Finzla_Tech_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace Finzla_Tech_Project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<DerivedRecord> DerivedRecords => Set<DerivedRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.ExternalTransactionId)
                .IsUnique();

            modelBuilder.Entity<DerivedRecord>()
                .HasOne(d => d.Transaction)
                .WithOne(t => t.DerivedRecord)
                .HasForeignKey<DerivedRecord>(d => d.TransactionId);
        }
    }
}






///
//
//
//
//
//

// Precision for money columns
//modelBuilder.Entity<Transaction>()
//    .Property(t => t.Amount)
//    .HasColumnType("numeric(18,4)");

//modelBuilder.Entity<DerivedRecord>()
//    .Property(d => d.FeeAmount)
//    .HasColumnType("numeric(18,4)");
