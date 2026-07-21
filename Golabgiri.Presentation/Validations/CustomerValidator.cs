using FluentValidation;
using Golabgiri.Application.Dtos;
using Golabgiri.Domain.Entities.Customers;
using Golabgiri.Presentation.Constants;

namespace Golabgiri.Presentation.Validations;

public class CustomerValidator:AbstractValidator<CreateCustomerDto>
{
    public CustomerValidator()
    {
        RuleFor(c=>c.Name)
            .NotNull().WithMessage(Messages.Required)
            .MaximumLength(LengthConstance.NameMaxLength).WithMessage(Messages.MaxLength);
        
        RuleFor(c=>c.Family)
            .NotNull().WithMessage(Messages.Required)
            .MaximumLength(LengthConstance.NameMaxLength).WithMessage(Messages.MaxLength);

        RuleFor(c => c.CustomerType)
            .NotNull().WithMessage(Messages.Required);
        
        RuleFor(c=>c.PhoneNumber)
            .NotNull().WithMessage(Messages.Required)
            .MaximumLength(LengthConstance.PhoneNumberMaxLength).WithMessage(Messages.MaxLength); 
        
    }
    
}