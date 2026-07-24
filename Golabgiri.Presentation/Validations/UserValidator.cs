using FluentValidation;
using Golabgiri.Presentation.Constants;
using Golabgiri.Presentation.Contracts.Users;

namespace Golabgiri.Presentation.Validations;

public class UserValidator:AbstractValidator<CreateUserResponse>
{
    public UserValidator()
    {
        RuleFor(c => c.Password)
            .NotNull().WithMessage(Messages.Required)
            .MaximumLength(LengthConstance.NameMaxLength).WithMessage(Messages.MaxLength);
        
        RuleFor(c => c.UserName)
            .NotNull().WithMessage(Messages.Required)
            .MaximumLength(LengthConstance.NameMaxLength).WithMessage(Messages.MaxLength);
    }
}