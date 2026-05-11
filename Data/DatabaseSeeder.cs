using Microsoft.EntityFrameworkCore;
using TransactionApi.Entities;
using TransactionApi.Enums;

namespace TransactionApi.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await dbContext.Database.MigrateAsync(cancellationToken);

            if (await dbContext.BankTransactions.AnyAsync(cancellationToken))
            {
                dbContext.BankTransactions.RemoveRange(dbContext.BankTransactions);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            var hasSeedData =
                await dbContext.Customers.AnyAsync(cancellationToken) ||
                await dbContext.Accounts.AnyAsync(cancellationToken) ||
                await dbContext.Beneficiaries.AnyAsync(cancellationToken);

            if (hasSeedData)
            {
                return;
            }

            var now = DateTime.UtcNow;

            var customers = new List<Customer>
            {
                new()
                {
                    CustomerNumber = "CUS-AZ-0001",
                    FirstName = "Ali",
                    LastName = "Mammadov",
                    DateOfBirth = new DateTime(1989, 4, 12, 0, 0, 0, DateTimeKind.Utc),
                    Email = "ali.mammadov@example.az",
                    PhoneNumber = "+994501110001",
                    NationalIdNumber = "AZE0000001",
                    TaxNumber = "TIN0000001",
                    StreetAddress = "Nizami Street 10",
                    City = "Baku",
                    State = "Baku",
                    Country = "Azerbaijan",
                    PostalCode = "AZ1000",
                    Occupation = "Financial Analyst",
                    KycStatus = KycStatus.Verified,
                    KycReviewedAtUtc = now,
                    KycReviewedBy = "Seeder",
                    RiskLevel = RiskLevel.Low,
                    IsActive = true
                },
                new()
                {
                    CustomerNumber = "CUS-AZ-0002",
                    FirstName = "Leyla",
                    LastName = "Hasanova",
                    DateOfBirth = new DateTime(1991, 8, 21, 0, 0, 0, DateTimeKind.Utc),
                    Email = "leyla.hasanova@example.az",
                    PhoneNumber = "+994501110002",
                    NationalIdNumber = "AZE0000002",
                    TaxNumber = "TIN0000002",
                    StreetAddress = "Tbilisi Avenue 45",
                    City = "Baku",
                    State = "Baku",
                    Country = "Azerbaijan",
                    PostalCode = "AZ1012",
                    Occupation = "Project Manager",
                    KycStatus = KycStatus.Verified,
                    KycReviewedAtUtc = now,
                    KycReviewedBy = "Seeder",
                    RiskLevel = RiskLevel.Low,
                    IsActive = true
                },
                new()
                {
                    CustomerNumber = "CUS-AZ-0003",
                    FirstName = "Rashad",
                    LastName = "Aliyev",
                    DateOfBirth = new DateTime(1985, 1, 17, 0, 0, 0, DateTimeKind.Utc),
                    Email = "rashad.aliyev@example.az",
                    PhoneNumber = "+994501110003",
                    NationalIdNumber = "AZE0000003",
                    TaxNumber = "TIN0000003",
                    StreetAddress = "Heydar Aliyev Avenue 88",
                    City = "Ganja",
                    State = "Ganja",
                    Country = "Azerbaijan",
                    PostalCode = "AZ2000",
                    Occupation = "Civil Engineer",
                    KycStatus = KycStatus.Verified,
                    KycReviewedAtUtc = now,
                    KycReviewedBy = "Seeder",
                    RiskLevel = RiskLevel.Medium,
                    IsActive = true
                },
                new()
                {
                    CustomerNumber = "CUS-AZ-0004",
                    FirstName = "Nigar",
                    LastName = "Karimova",
                    DateOfBirth = new DateTime(1993, 6, 5, 0, 0, 0, DateTimeKind.Utc),
                    Email = "nigar.karimova@example.az",
                    PhoneNumber = "+994501110004",
                    NationalIdNumber = "AZE0000004",
                    TaxNumber = "TIN0000004",
                    StreetAddress = "20 January Street 7",
                    City = "Sumqayit",
                    State = "Sumqayit",
                    Country = "Azerbaijan",
                    PostalCode = "AZ5000",
                    Occupation = "UX Designer",
                    KycStatus = KycStatus.Verified,
                    KycReviewedAtUtc = now,
                    KycReviewedBy = "Seeder",
                    RiskLevel = RiskLevel.Low,
                    IsActive = true
                },
                new()
                {
                    CustomerNumber = "CUS-AZ-0005",
                    FirstName = "Tural",
                    LastName = "Safarov",
                    DateOfBirth = new DateTime(1987, 11, 29, 0, 0, 0, DateTimeKind.Utc),
                    Email = "tural.safarov@example.az",
                    PhoneNumber = "+994501110005",
                    NationalIdNumber = "AZE0000005",
                    TaxNumber = "TIN0000005",
                    StreetAddress = "Shaki Ring Road 14",
                    City = "Shaki",
                    State = "Shaki",
                    Country = "Azerbaijan",
                    PostalCode = "AZ5500",
                    Occupation = "Business Owner",
                    KycStatus = KycStatus.Verified,
                    KycReviewedAtUtc = now,
                    KycReviewedBy = "Seeder",
                    RiskLevel = RiskLevel.Medium,
                    IsActive = true
                }
            };

            dbContext.Customers.AddRange(customers);
            await dbContext.SaveChangesAsync(cancellationToken);

            var accounts = new List<Account>
            {
                CreateAccount(customers[0].Id, "1000000001", "AZ00BANK00011000000001", "AZN", "0001", AccountType.Checking, 12500m, 12500m, 0m, 5000m, false, 0m),
                CreateAccount(customers[1].Id, "1000000002", "AZ00BANK00011000000002", "AZN", "0001", AccountType.Savings, 8600m, 8600m, 0m, 4000m, false, 3.5m),
                CreateAccount(customers[2].Id, "1000000003", "AZ00BANK00021000000003", "AZN", "0002", AccountType.Checking, 15400m, 15400m, 0m, 6000m, false, 0m),
                CreateAccount(customers[3].Id, "1000000004", "AZ00BANK00031000000004", "AZN", "0003", AccountType.Checking, 9200m, 9200m, 0m, 4500m, false, 0m),
                CreateAccount(customers[3].Id, "1000000005", "AZ00BANK00031000000005", "USD", "0003", AccountType.Savings, 3100m, 3100m, 0m, 2000m, false, 2.1m),
                CreateAccount(customers[4].Id, "1000000006", "AZ00BANK00041000000006", "AZN", "0004", AccountType.Business, 28750m, 28750m, 5000m, 10000m, true, 0m),
                CreateAccount(customers[4].Id, "1000000007", "AZ00BANK00041000000007", "EUR", "0004", AccountType.Savings, 5400m, 5400m, 0m, 2500m, false, 1.8m)
            };

            dbContext.Accounts.AddRange(accounts);

            var beneficiaries = new List<Beneficiary>
            {
                CreateBeneficiary(customers[0].Id, "Aysel", "Aysel Karimli", "Kapital Bank", "KAPB", "2001", "2000000001", "AZ00KAPB20012000000001", "Azerbaijan", "AZN", "Friend", true),
                CreateBeneficiary(customers[1].Id, "Murad", "Murad Huseynov", "ABB", "ABBK", "2002", "2000000002", "AZ00ABBK20022000000002", "Azerbaijan", "AZN", "Brother", true),
                CreateBeneficiary(customers[2].Id, "Gunel", "Gunel Ismayilova", "PASHA Bank", "PASH", "2003", "2000000003", "AZ00PASH20032000000003", "Azerbaijan", "AZN", "Sister", true),
                CreateBeneficiary(customers[3].Id, "Elvin", "Elvin Jafarov", "Unibank", "UNIB", "2004", "2000000004", "AZ00UNIB20042000000004", "Azerbaijan", "USD", "Colleague", false),
                CreateBeneficiary(customers[4].Id, "Sabina", "Sabina Miriyeva", "Yelo Bank", "YELO", "2005", "2000000005", "AZ00YELO20052000000005", "Azerbaijan", "EUR", "Vendor", true)
            };

            dbContext.Beneficiaries.AddRange(beneficiaries);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private static Account CreateAccount(
            int customerId,
            string accountNumber,
            string iban,
            string currency,
            string branchCode,
            AccountType accountType,
            decimal balance,
            decimal availableBalance,
            decimal creditLimit,
            decimal dailyTransferLimit,
            bool isOverdraftAllowed,
            decimal interestRate)
        {
            return new Account
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                Iban = iban,
                Currency = currency,
                BranchCode = branchCode,
                AccountType = accountType,
                Status = AccountStatus.Active,
                Balance = balance,
                AvailableBalance = availableBalance,
                CreditLimit = creditLimit,
                DailyTransferLimit = dailyTransferLimit,
                IsOverdraftAllowed = isOverdraftAllowed,
                InterestRate = interestRate,
                OpenedAtUtc = DateTime.UtcNow
            };
        }

        private static Beneficiary CreateBeneficiary(
            int customerId,
            string nickname,
            string beneficiaryName,
            string bankName,
            string bankCode,
            string branchCode,
            string accountNumber,
            string iban,
            string country,
            string currency,
            string relationship,
            bool isTrusted)
        {
            return new Beneficiary
            {
                CustomerId = customerId,
                Nickname = nickname,
                BeneficiaryName = beneficiaryName,
                BankName = bankName,
                BankCode = bankCode,
                BranchCode = branchCode,
                AccountNumber = accountNumber,
                Iban = iban,
                Country = country,
                Currency = currency,
                Relationship = relationship,
                IsTrusted = isTrusted,
                IsActive = true
            };
        }
    }
}
