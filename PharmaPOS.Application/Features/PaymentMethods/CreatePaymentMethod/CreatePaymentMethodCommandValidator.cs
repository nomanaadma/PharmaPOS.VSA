using FluentValidation;
using PharmaPOS.Application.Features.PaymentMethods.Common;

namespace PharmaPOS.Application.Features.PaymentMethods.CreatePaymentMethod;

public class CreatePaymentMethodCommandValidator : AbstractValidator<CreatePaymentMethodCommand>
{
    public CreatePaymentMethodCommandValidator()
    {
        RuleFor(x => x.Request)
            .SetValidator(new PaymentMethodRequestValidator());
    }
}
