using FluentValidation;
using Golabgiri.Application.Dtos;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Presentation.Constants;

namespace Golabgiri.Presentation.Validations;

public class UnitValidator:AbstractValidator<CreateUnitDto>
{
    public UnitValidator()
    {
        RuleFor(c => c.Name)
            .NotNull().WithMessage(Messages.Required)
            .MaximumLength(LengthConstance.UnitNameMaxLength).WithMessage(Messages.MaxLength);
    }
}