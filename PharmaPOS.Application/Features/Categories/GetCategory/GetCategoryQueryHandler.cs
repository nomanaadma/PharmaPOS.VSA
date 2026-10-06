using ErrorOr;
using Mapster;
using MediatR;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Categories.Common;
using PharmaPOS.Domain.CategoryAggregate;
using PharmaPOS.Domain.Common.Errors;

namespace PharmaPOS.Application.Features.Categories.GetCategory;

public class GetCategoryQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetCategoryQuery, ErrorOr<CategoryResponse>>
{
	public async Task<ErrorOr<CategoryResponse>> Handle(GetCategoryQuery query, CancellationToken ct)
	{
		var category = await context.Categories.FindAsync([query.Id], ct);
		if (category == null)
			return CommonErrors<Category>.NotFound(query.Id);

		var categoryResponse = category.Adapt<CategoryResponse>();
		return categoryResponse;
	}
}

