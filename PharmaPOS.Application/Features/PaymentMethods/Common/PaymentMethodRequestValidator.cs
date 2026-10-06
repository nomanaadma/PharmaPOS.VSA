using FluentValidation;

using PharmaPOS.Application.Features.PaymentMethods.Common;


namespace PharmaPOS.Application.Features.PaymentMethods.Common;

public class PaymentMethodRequestValidator : AbstractValidator<PaymentMethodRequest>
{
public PaymentMethodRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Payment Method Name is required.")
            .MaximumLength(100).WithMessage("Payment Method Name cannot exceed 100 characters.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid status value.");
    }
}




