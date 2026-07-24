using FluentValidation;
using Golabgiri.Presentation.Constants;
using Golabgiri.Presentation.Contracts.Customers;

namespace Golabgiri.Presentation.Validations;

public class CustomerValidator:AbstractValidator<CreateCustomerRequest>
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