using FluentValidation;
using Golabgiri.Application.Dtos;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Presentation.Constants;

namespace Golabgiri.Presentation.Validations;

public class ProductValidator:AbstractValidator<CreateProductDto>
{
    public ProductValidator()
    {
        RuleFor(c => c.Name)
            .NotNull().WithMessage(Messages.Required)
            .MaximumLength(LengthConstance.NameMaxLength).WithMessage(Messages.MaxLength);
        
        RuleFor(c=>c.UnitPrice)
            .NotNull().WithMessage(Messages.Required);
        
        RuleFor(c=>c.ProductUnitId)
            .NotNull().WithMessage(Messages.Required);
    }
}