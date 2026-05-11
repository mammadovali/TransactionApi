using Microsoft.EntityFrameworkCore;
using TransactionApi.Entities;

namespace TransactionApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
        public DbSet<BankTransaction> BankTransactions => Set<BankTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.CustomerNumber).IsUnique();
                entity.HasIndex(x => x.Email).IsUnique();
                entity.HasIndex(x => x.PhoneNumber).IsUnique();
                entity.HasIndex(x => x.NationalIdNumber).IsUnique();

                entity.Property(x => x.CustomerNumber).HasMaxLength(20).IsRequired();
                entity.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.LastName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.MiddleName).HasMaxLength(100);
                entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
                entity.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
                entity.Property(x => x.NationalIdNumber).HasMaxLength(50).IsRequired();
                entity.Property(x => x.TaxNumber).HasMaxLength(50);
                entity.Property(x => x.StreetAddress).HasMaxLength(250).IsRequired();
                entity.Property(x => x.City).HasMaxLength(100).IsRequired();
                entity.Property(x => x.State).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Country).HasMaxLength(100).IsRequired();
                entity.Property(x => x.PostalCode).HasMaxLength(20).IsRequired();
                entity.Property(x => x.Occupation).HasMaxLength(100);
                entity.Property(x => x.KycReviewedBy).HasMaxLength(100);
                entity.Property(x => x.KycRejectionReason).HasMaxLength(500);
            });

            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Accounts");
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.AccountNumber).IsUnique();
                entity.HasIndex(x => x.Iban).IsUnique();

                entity.Property(x => x.AccountNumber).HasMaxLength(30).IsRequired();
                entity.Property(x => x.Iban).HasMaxLength(34).IsRequired();
                entity.Property(x => x.Currency).HasMaxLength(3).IsRequired();
                entity.Property(x => x.BranchCode).HasMaxLength(20).IsRequired();
                entity.Property(x => x.Balance).HasPrecision(18, 2);
                entity.Property(x => x.AvailableBalance).HasPrecision(18, 2);
                entity.Property(x => x.CreditLimit).HasPrecision(18, 2);
                entity.Property(x => x.DailyTransferLimit).HasPrecision(18, 2);
                entity.Property(x => x.InterestRate).HasPrecision(5, 2);

                entity.HasOne(x => x.Customer)
                    .WithMany(x => x.Accounts)
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Beneficiary>(entity =>
            {
                entity.ToTable("Beneficiaries");
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => new { x.CustomerId, x.AccountNumber }).IsUnique();
                entity.HasIndex(x => x.Iban).IsUnique(false);

                entity.Property(x => x.Nickname).HasMaxLength(100).IsRequired();
                entity.Property(x => x.BeneficiaryName).HasMaxLength(150).IsRequired();
                entity.Property(x => x.BankName).HasMaxLength(150).IsRequired();
                entity.Property(x => x.BankCode).HasMaxLength(20).IsRequired();
                entity.Property(x => x.BranchCode).HasMaxLength(20).IsRequired();
                entity.Property(x => x.AccountNumber).HasMaxLength(30).IsRequired();
                entity.Property(x => x.Iban).HasMaxLength(34).IsRequired();
                entity.Property(x => x.SwiftCode).HasMaxLength(20);
                entity.Property(x => x.Country).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Currency).HasMaxLength(3).IsRequired();
                entity.Property(x => x.Relationship).HasMaxLength(100);

                entity.HasOne(x => x.Customer)
                    .WithMany(x => x.Beneficiaries)
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<BankTransaction>(entity =>
            {
                entity.ToTable("BankTransactions");
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.TransactionReference).IsUnique();
                entity.HasIndex(x => x.ExternalReference).IsUnique(false);
                entity.HasIndex(x => x.TransactionStatus);
                entity.HasIndex(x => x.InitiatedAtUtc);

                entity.Property(x => x.TransactionReference).HasMaxLength(50).IsRequired();
                entity.Property(x => x.ExternalReference).HasMaxLength(50);
                entity.Property(x => x.Amount).HasPrecision(18, 2);
                entity.Property(x => x.FeeAmount).HasPrecision(18, 2);
                entity.Property(x => x.TaxAmount).HasPrecision(18, 2);
                entity.Property(x => x.ExchangeRate).HasPrecision(18, 6);
                entity.Property(x => x.SourceCurrency).HasMaxLength(3).IsRequired();
                entity.Property(x => x.DestinationCurrency).HasMaxLength(3).IsRequired();
                entity.Property(x => x.SourceBalanceBefore).HasPrecision(18, 2);
                entity.Property(x => x.SourceBalanceAfter).HasPrecision(18, 2);
                entity.Property(x => x.DestinationBalanceBefore).HasPrecision(18, 2);
                entity.Property(x => x.DestinationBalanceAfter).HasPrecision(18, 2);
                entity.Property(x => x.Description).HasMaxLength(500);
                entity.Property(x => x.Remarks).HasMaxLength(1000);
                entity.Property(x => x.FailureReason).HasMaxLength(500);
                entity.Property(x => x.CreatedBy).HasMaxLength(100);
                entity.Property(x => x.ApprovedBy).HasMaxLength(100);
                entity.Property(x => x.ClientIpAddress).HasMaxLength(64);
                entity.Property(x => x.DeviceId).HasMaxLength(100);
                entity.Property(x => x.CorrelationId).HasMaxLength(100);

                entity.HasOne(x => x.SourceAccount)
                    .WithMany(x => x.OutgoingTransactions)
                    .HasForeignKey(x => x.SourceAccountId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.DestinationAccount)
                    .WithMany(x => x.IncomingTransactions)
                    .HasForeignKey(x => x.DestinationAccountId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Beneficiary)
                    .WithMany(x => x.Transactions)
                    .HasForeignKey(x => x.BeneficiaryId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
