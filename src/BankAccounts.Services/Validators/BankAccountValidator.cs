using BankAccounts.Commons.Dtos;
using FluentValidation;

namespace BankAccounts.Services.Validators;
public class BankAccountValidator : AbstractValidator<BankAccountDto>
{
    public BankAccountValidator()
    {
        RuleFor(x => x.AccountNumber)
            .NotNull()
            .NotEmpty()
            .WithMessage("{PropertyName} is required");
        RuleFor(x => x.OwnerName)
           .NotNull()
           .NotEmpty()
           .WithMessage("{PropertyName} is required");
        RuleFor(x => x.CreatedAt)
           .NotNull()
           .WithMessage("{PropertyName} is required");
    }
}
