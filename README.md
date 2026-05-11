# Transaction API

A mini banking transaction demo API built with ASP.NET Core 8, Entity Framework Core, PostgreSQL, MediatR, and FluentValidation.

This project models a simple banking ecosystem with:
- customers
- accounts
- beneficiaries
- transactions

The application follows a CQRS-style structure with separate `Commands` and `Queries` folders for each module.

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- PostgreSQL
- MediatR
- FluentValidation
- Swagger / OpenAPI

## Features

### Customer Management
- Register a customer
- Get customer details
- Update customer profile
- Update KYC status
- List a customer’s accounts

### Account Management
- Create an account for an existing customer
- Get account details
- Get account transaction history
- Change account status

### Beneficiary Management
- Save a beneficiary
- List a customer’s beneficiaries
- Delete a beneficiary

### Transaction Management
- Transfer funds between accounts
- Transfer funds to a saved beneficiary
- Deposit funds
- Withdraw funds
- Get transaction by reference
- Get global transaction history

## Architecture

The solution is organized around CQRS.

- `Business/Commands`
  Write operations and their handlers
- `Business/Queries`
  Read operations and their handlers
- `Business/Common`
  Shared behaviors, exceptions, services, and mappings
- `Controllers`
  Thin API controllers that delegate to MediatR
- `Data`
  `ApplicationDbContext`, database connection factory, and database seeder
- `Entities`
  Database entity classes
- `Enums`
  Application enums for statuses, types, channels, and risk levels
- `Migrations`
  EF Core migrations

## Validation

FluentValidation is applied through a MediatR pipeline behavior.

That means:
- request validation happens before command/query handlers run
- controllers stay thin
- validation rules are defined close to each request type

## Database

The project uses PostgreSQL with EF Core Code First.

Connection string key:

```json
"ConnectionStrings": {
  "PostgreSql": "Host=localhost;Port=5432;Database=TransactionDb;Username=postgres;Password=YourStrongPassword;"
}
```

Update the username and password in:
- `appsettings.json`
- `appsettings.Development.json`

## Seed Data

The application includes a startup seeder in `Data/DatabaseSeeder.cs`.

On startup it:
- applies pending migrations
- removes all rows from `BankTransactions`
- seeds 5 Azerbaijani customers if customer/account/beneficiary tables are empty
- seeds 7 accounts total
- seeds 1 beneficiary per customer

Seeded structure:
- first 3 customers have 1 account each
- last 2 customers have 2 accounts each
- every customer has 1 beneficiary

`BankTransactions` is intentionally kept empty so transaction scenarios can be tested through the API.

## Requirements

Before running the project, make sure you have:

- .NET 8 SDK
- PostgreSQL installed locally
- a PostgreSQL server running on port `5432` or a matching custom connection string

## Main API Routes

### Customers

- `POST /api/customers`
- `GET /api/customers/{id}`
- `PUT /api/customers/{id}`
- `GET /api/customers/{id}/accounts`
- `PATCH /api/customers/{id}/kyc`

### Accounts

- `POST /api/accounts`
- `GET /api/accounts/{id}`
- `GET /api/accounts/{id}/transactions`
- `PATCH /api/accounts/{id}/status`

### Beneficiaries

- `POST /api/beneficiaries`
- `GET /api/customers/{customerId}/beneficiaries`
- `DELETE /api/beneficiaries/{id}`

### Transactions

- `POST /api/transactions/transfer`
- `POST /api/transactions/deposit`
- `POST /api/transactions/withdraw`
- `GET /api/transactions/{reference}`
- `GET /api/transactions/history`

## Important Business Rules

### Customers
- new customers are created with `KycStatus.Pending`
- KYC can be updated to `Verified` or `Rejected`

### Accounts
- accounts can only be created for existing, active, KYC-verified customers
- a closed account cannot be reactivated
- an account balance must be zero before closing the account

### Transactions
- source and destination accounts must be active
- transfer amount must be positive
- fee and tax cannot be negative
- source and destination accounts cannot be the same for transfer
- beneficiary must belong to the source account owner
- transfer and beneficiary transfer currently support same-currency operations only
- available balance and daily transfer limit checks are enforced

## Typical Demo Flow

If you want to test the system manually:

1. Run the API so the seed data is inserted
2. Use seeded customers and accounts for test scenarios
3. Create deposits first to increase balances if needed
4. Run transfer and withdrawal tests
5. Query transaction history and transaction references

Recommended order:

1. `POST /api/transactions/deposit`
2. `POST /api/transactions/transfer`
3. `POST /api/transactions/withdraw`
4. `GET /api/transactions/history`
5. `GET /api/transactions/{reference}`

## Development Notes

- The project currently uses a single Web API project for simplicity
- CQRS is implemented structurally with MediatR requests and handlers
- Controllers intentionally contain minimal business logic
- Seed data is designed for local/demo use, not production
