using FluentValidation;
using PharmaPOS.Application.Features.Billings.Common;

namespace PharmaPOS.Application.Features.Billings.UpdateBill;

public class UpdateBillCommandValidator : AbstractValidator<UpdateBillCommand>
{
    public UpdateBillCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Bill ID is required for update.");
            
        RuleFor(x => x.Request)
            .SetValidator(new BillingRequestValidator());
    }
}
