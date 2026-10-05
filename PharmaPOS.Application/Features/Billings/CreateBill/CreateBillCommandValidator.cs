using FluentValidation;
using PharmaPOS.Application.Features.Billings.Common;

namespace PharmaPOS.Application.Features.Billings.CreateBill;

public class CreateBillCommandValidator : AbstractValidator<CreateBillCommand>
{
    public CreateBillCommandValidator()
    {
        RuleFor(x => x.Request).SetValidator(new BillingRequestValidator());
    }
}
