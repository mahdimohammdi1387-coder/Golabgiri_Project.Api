using FluentValidation;
using Golabgiri.Application.Dtos;
using Golabgiri.Presentation.Constants;

namespace Golabgiri.Presentation.Validations;

public class UserValidator:AbstractValidator<CreateUserDto>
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