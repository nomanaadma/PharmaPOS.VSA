using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Categories.DeleteCategory;

[AuthorizeCommand(Permissions = Permissions.Category.Delete)]
public record DeleteCategoryCommand(int Id) : IRequest<ErrorOr<Deleted>>;
