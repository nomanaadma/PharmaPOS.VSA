using FluentValidation;
using PharmaPOS.Application.Features.Categories.Common;

namespace PharmaPOS.Application.Features.Categories.CreateCategory;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Request)
            .SetValidator(new CategoryRequestValidator());
    }
}
