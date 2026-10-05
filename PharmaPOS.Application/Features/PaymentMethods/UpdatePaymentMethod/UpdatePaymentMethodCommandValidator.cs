using FluentValidation;
using PharmaPOS.Application.Features.PaymentMethods.Common;

namespace PharmaPOS.Application.Features.PaymentMethods.UpdatePaymentMethod;

public class UpdatePaymentMethodCommandValidator : AbstractValidator<UpdatePaymentMethodCommand>
{
    public UpdatePaymentMethodCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Payment Method ID is required for update.");
            
        RuleFor(x => x.Request)
            .SetValidator(new PaymentMethodRequestValidator());
    }
}
