using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Domain.BatchAggregate;
using PharmaPOS.Shared.Enums;

namespace PharmaPOS.Application.Features.Batches.Common;

public static class BatchQueryExtensions
{
	public static async Task<Batch?> GetBatchAsync(this IQueryable<Batch> query, int medicineId, int batchId, CancellationToken ct = default)
	{
		return await query
			.Include(b => b.Pricing)
			.FirstOrDefaultAsync(b => b.MedicineId == medicineId && b.Id == batchId, ct);
	}

	public static async Task<Dictionary<int, Batch>> GetBatchByIdsAsync(this IQueryable<Batch> query, List<int> batchIds, CancellationToken ct = default)
	{
		return await query
			.Where(b => batchIds.Contains(b.Id))
			.ToDictionaryAsync(b => b.Id, ct);
	}

	public static async Task<List<Batch>> GetBatchesByPurchaseIdAsync(this IQueryable<Batch> query, int purchaseId, CancellationToken ct = default)
	{
		return await query
			.Where(b => b.PurchaseId == purchaseId)
			.ToListAsync(ct);
	}
}
