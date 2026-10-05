using FluentValidation;
using PharmaPOS.Application.Features.Purchases.Common;

namespace PharmaPOS.Application.Features.Purchases.UpdatePurchase;

public class UpdatePurchaseCommandValidator : AbstractValidator<UpdatePurchaseCommand>
{
    public UpdatePurchaseCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Purchase ID is required for update.");
            
        RuleFor(x => x.Request)
            .SetValidator(new PurchaseRequestValidator());
    }
}
