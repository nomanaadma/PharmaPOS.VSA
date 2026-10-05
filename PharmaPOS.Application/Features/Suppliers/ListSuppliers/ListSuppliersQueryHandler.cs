using Mapster;
using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

using PharmaPOS.Application.Features.Suppliers.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Suppliers.ListSuppliers;

public class ListSuppliersQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListSuppliersQuery, List<SupplierResponse>>
{
	public async Task<List<SupplierResponse>> Handle(ListSuppliersQuery query, CancellationToken ct)
	{
		var suppliers = await context.Suppliers.OrderByDescending(c => c.CreatedDate).ToListAsync(ct);
		var suppliersResponse = suppliers.Adapt<List<SupplierResponse>>();
		return suppliersResponse;
	}
}

