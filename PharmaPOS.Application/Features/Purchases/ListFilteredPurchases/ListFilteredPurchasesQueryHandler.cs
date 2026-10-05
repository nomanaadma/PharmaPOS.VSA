using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

using PharmaPOS.Application.Features.Purchases.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Purchases.ListFilteredPurchases;

public class ListFilteredPurchasesQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListFilteredPurchasesQuery, DataTableResponse<PurchaseListResponse>>
{
	public async Task<DataTableResponse<PurchaseListResponse>> Handle(ListFilteredPurchasesQuery query, CancellationToken ct)
	{
		return await context.GetFilteredPurchasesAsync(query.Request, query.Columns, ct);
	}
}

