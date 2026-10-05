using FluentValidation;
using PharmaPOS.Application.Features.Medicines.Common;

namespace PharmaPOS.Application.Features.Medicines.CreateMedicine;

public class CreateMedicineCommandValidator : AbstractValidator<CreateMedicineCommand>
{
    public CreateMedicineCommandValidator()
    {
        RuleFor(x => x.Request)
            .SetValidator(new MedicineRequestValidator());
    }
}
