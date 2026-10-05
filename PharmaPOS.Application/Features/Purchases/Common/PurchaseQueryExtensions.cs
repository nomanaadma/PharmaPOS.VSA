using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Application.Helpers;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Requests;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.PurchaseAggregate;

namespace PharmaPOS.Application.Features.Purchases.Common;

public static class PurchaseQueryExtensions
{
	public static async Task<DataTableResponse<PurchaseListResponse>> GetFilteredPurchasesAsync(
		this ApplicationDbContext context,
		DataTableRequest request, 
		DataTableColumnMap<PurchaseListResponse> columns, 
		CancellationToken ct = default)
	{
		var query = context.Purchases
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

		return await query.ToDataTableAsync(request, columns, ct);
	}

	public static async Task<bool> HasPurchasesBySupplierAsync(this IQueryable<Purchase> query, int supplierId, CancellationToken ct = default)
	{
		return await query.AnyAsync(p => p.SupplierId == supplierId, ct);
	}
}
