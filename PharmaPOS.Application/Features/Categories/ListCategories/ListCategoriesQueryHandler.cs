using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Categories.Common;

namespace PharmaPOS.Application.Features.Categories.ListCategories;

public class ListCategoriesQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListCategoriesQuery, List<CategoryResponse>>
{
	public async Task<List<CategoryResponse>> Handle(ListCategoriesQuery query, CancellationToken ct)
	{
		var categories = await context.Categories.ToListAsync(ct);
		var categoriesResponse = categories.Adapt<List<CategoryResponse>>();
		return categoriesResponse;
	}
}

