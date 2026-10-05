using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Categories.ListCategories;

[AuthorizeCommand(Permissions = Permissions.Category.List)]
public record ListCategoriesQuery : IRequest<List<CategoryResponse>>;
