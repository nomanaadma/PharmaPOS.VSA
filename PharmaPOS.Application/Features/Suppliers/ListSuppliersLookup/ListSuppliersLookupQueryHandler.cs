using MediatR;
using PharmaPOS.Application.Interfaces;

using PharmaPOS.Application.Common.Models;


using PharmaPOS.Application.Features.Suppliers.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Suppliers.ListSuppliersLookup;

public class ListSuppliersLookupQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListSuppliersLookupQuery, IEnumerable<LookupItem>>
{
	public async Task<IEnumerable<LookupItem>> Handle(ListSuppliersLookupQuery query, CancellationToken ct)
	{
		return await context.Suppliers
			.OrderBy(s => s.Name)
			.Select(s => new LookupItem(s.Id.ToString(), s.Name))
			.ToListAsync(ct);
	}
}






