using FluentValidation;
using Golabgiri.Presentation.Constants;
using Golabgiri.Presentation.Contracts.Products;

namespace Golabgiri.Presentation.Validations;

public class ProductValidator:AbstractValidator<CreateProductResponse>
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