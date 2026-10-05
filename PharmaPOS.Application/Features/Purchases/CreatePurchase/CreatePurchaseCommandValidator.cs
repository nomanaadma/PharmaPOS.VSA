using FluentValidation;
using PharmaPOS.Application.Features.Purchases.Common;

namespace PharmaPOS.Application.Features.Purchases.CreatePurchase;

public class CreatePurchaseCommandValidator : AbstractValidator<CreatePurchaseCommand>
{
    public CreatePurchaseCommandValidator()
    {
        RuleFor(x => x.Request)
            .SetValidator(new PurchaseRequestValidator());
    }
}
