using FluentValidation;
using TransactionApi.Enums;

namespace TransactionApi.Business.Commands.Account.CreateAccount
{
    public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountCommandValidator()
        {
            RuleFor(x => x.CustomerId).GreaterThan(0);
            RuleFor(x => x.Currency).NotEmpty().Length(3);
            RuleFor(x => x.BranchCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.AccountType).IsInEnum().NotEqual(AccountType.Loan);
            RuleFor(x => x.InitialDeposit).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CreditLimit).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DailyTransferLimit).GreaterThanOrEqualTo(0);
            RuleFor(x => x.InterestRate).GreaterThanOrEqualTo(0).LessThanOrEqualTo(100);
        }
    }
}
