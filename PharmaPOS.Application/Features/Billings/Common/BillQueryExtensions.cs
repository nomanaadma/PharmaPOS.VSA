using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Application.Helpers;
using PharmaPOS.Contracts.Requests;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.BillingAggregate;

namespace PharmaPOS.Application.Features.Billings.Common;

public static class BillQueryExtensions
{
	public static async Task<List<BillItem>> GetBillItemsForBatchesAsync(this IQueryable<BillItem> query, List<int> batchIds, CancellationToken ct = default)
	{
		return await query
			.Where(bi => batchIds.Contains(bi.BatchId))
			.ToListAsync(ct);
	}

	public static async Task<DataTableResponse<BillingListResponse>> GetFilteredBillsAsync(
		this IQueryable<Bill> query,
		DataTableRequest request, 
		DataTableColumnMap<BillingListResponse> columns, 
		CancellationToken ct = default)
	{
		var mappedQuery = query.Select(b => new BillingListResponse {
			Id = b.Id,
			Date = b.Date,
			SubTotal = b.SubTotal,
			Tax = b.Tax,
			Discount = b.Discount,
			Amount = b.Amount,
			Note = b.Note,
			Name = b.Name
		}).AsQueryable();
		
		return await mappedQuery.ToDataTableAsync(request, columns, ct);
	}

	public static async Task<Bill?> GetBillWithItemsAsync(this IQueryable<Bill> query, int id, CancellationToken ct = default)
	{
		return await query
			.Include(b => b.Items)
			.FirstOrDefaultAsync(b => b.Id == id, ct);
	}
	
	public static async Task<List<Bill>> GetRecentBillsAsync(this IQueryable<Bill> query, int customerId, string? email, CancellationToken ct = default)
	{
		return await query
			.Where(b => b.CustomerId == customerId || (email != null && b.Email == email))
			.OrderByDescending(b => b.Date)
			.Take(20)
			.ToListAsync(ct);
	}

	public static async Task<bool> HasBillsByCustomerAsync(this IQueryable<Bill> query, int customerId, CancellationToken ct = default)
	{
		return await query.AnyAsync(b => b.CustomerId == customerId, ct);
	}
}
