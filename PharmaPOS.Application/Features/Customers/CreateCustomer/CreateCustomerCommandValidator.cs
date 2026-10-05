using FluentValidation;
using PharmaPOS.Application.Features.Customers.Common;

namespace PharmaPOS.Application.Features.Customers.CreateCustomer;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Request)
            .SetValidator(new CustomerRequestValidator());
    }
}
