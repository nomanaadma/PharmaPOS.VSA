using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Categories.Common;

namespace PharmaPOS.Application.Features.Categories.GetCategory;

[AuthorizeCommand(Permissions = Permissions.Category.Edit)]
public record GetCategoryQuery(int Id) : IRequest<ErrorOr<CategoryResponse>>;

