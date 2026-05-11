using FluentValidation;

namespace TransactionApi.Business.Commands.Customer.RegisterCustomer
{
    public class RegisterCustomerCommandValidator : AbstractValidator<RegisterCustomerCommand>
    {
        public RegisterCustomerCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.MiddleName).MaximumLength(100);
            RuleFor(x => x.DateOfBirth)
                .LessThan(DateTime.UtcNow.Date)
                .Must(x => x <= DateTime.UtcNow.AddYears(-18)).WithMessage("Customer must be at least 18 years old.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);
            RuleFor(x => x.NationalIdNumber).NotEmpty().MaximumLength(50);
            RuleFor(x => x.TaxNumber).MaximumLength(50);
            RuleFor(x => x.StreetAddress).NotEmpty().MaximumLength(250);
            RuleFor(x => x.City).NotEmpty().MaximumLength(100);
            RuleFor(x => x.State).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Occupation).MaximumLength(100);
        }
    }
}
