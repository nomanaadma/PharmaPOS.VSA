using FluentValidation;
using PharmaPOS.Application.Features.Suppliers.Common;

namespace PharmaPOS.Application.Features.Suppliers.CreateSupplier;

public class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
{
    public CreateSupplierCommandValidator()
    {
        RuleFor(x => x.Request)
            .SetValidator(new SupplierRequestValidator());
    }
}
