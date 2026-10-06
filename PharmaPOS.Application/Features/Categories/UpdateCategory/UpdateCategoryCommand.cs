using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Categories.Common;

namespace PharmaPOS.Application.Features.Categories.UpdateCategory;

[AuthorizeCommand(Permissions = Permissions.Category.Edit)]
public record UpdateCategoryCommand(int Id, CategoryRequest Request) : IRequest<ErrorOr<Updated>>;

