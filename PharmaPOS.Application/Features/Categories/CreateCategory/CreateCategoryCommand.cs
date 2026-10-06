using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Categories.Common;

namespace PharmaPOS.Application.Features.Categories.CreateCategory;

[AuthorizeCommand(Permissions = Permissions.Category.Add)]
public record CreateCategoryCommand(CategoryRequest Request) : IRequest<ErrorOr<Created>>;

