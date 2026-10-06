using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.Categories.Common;
using PharmaPOS.Application.Persistence;

using PharmaPOS.Application.Common.Models;


namespace PharmaPOS.Application.Features.Categories.ListCategoriesLookup;

public class ListCategoriesLookupQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListCategoriesLookupQuery, IEnumerable<LookupItem>>
{
	public async Task<IEnumerable<LookupItem>> Handle(ListCategoriesLookupQuery query, CancellationToken ct)
	{
		return await context.Categories
			.OrderBy(c => c.Name)
			.Select(c => new LookupItem(c.Id.ToString(), c.Name))
			.ToListAsync(ct);
	}
}




