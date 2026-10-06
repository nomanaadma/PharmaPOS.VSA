using MediatR;
using PharmaPOS.Application.Extensions;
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
		var mappedQuery = context.Purchases
			.AsNoTracking()
			.Join(context.Suppliers, p => p.SupplierId, s => s.Id, (p, s) => new PurchaseListResponse
			{
				Id = p.Id,
				Date = p.Date,
				SubTotal = p.SubTotal,
				Tax = p.Tax,
				Discount = p.Discount,
				Amount = p.Amount,
				Note = p.Note,
				SupplierName = s.Name
			});

		return await mappedQuery.ToDataTableAsync(query.Request, query.Columns, ct);
	}
}


