using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Domain.BatchAggregate;
using PharmaPOS.Shared.Enums;

namespace PharmaPOS.Application.Features.Batches.Common;

public static class BatchQueryExtensions
{
	private static string CurrentMonth => DateTime.UtcNow.ExpiryFormat();

	public static async Task<List<Batch>> GetNonExpiredBatchesAsync(this IQueryable<Batch> query, List<int> medicineIds, CancellationToken ct = default)
	{
		return await query
			.Where(b => medicineIds.Contains(b.MedicineId))
			.Where(b => string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), CurrentMonth) >= 0)
			.Where(b => b.Status == Status.Active)
			.ToListAsync(ct);
	}

	public static async Task<List<Batch>> GetNonExpiredBatchesAsync(this IQueryable<Batch> query, int medicineId, CancellationToken ct = default)
	{
		return await query
			.Where(b => b.MedicineId == medicineId)
			.Where(b => string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), CurrentMonth) >= 0)
			.Where(b => (b.Pricing.Qty - b.Sold) > 0)
			.Where(b => b.Status == Status.Active)
			.OrderBy(b => b.Expiry)
			.ToListAsync(ct);
	}

	public static async Task<List<Batch>> GetActiveBatchesAsync(this IQueryable<Batch> query, int medicineId, CancellationToken ct = default)
	{
		return await query
			.Where(b => b.MedicineId == medicineId)
			.Where(b => b.Status == Status.Active)
			.OrderBy(b => b.MedicineId)
			.Include(batch => batch.Pricing)
			.ToListAsync(ct);
	}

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

	public static async Task<bool> HasSoldBatchesAsync(this IQueryable<Batch> query, int purchaseId, CancellationToken ct = default)
	{
		return await query
			.AnyAsync(b => b.PurchaseId == purchaseId && b.Sold > 0, ct);
	}

	public static async Task DeleteBatchesByPurchaseIdAsync(this IQueryable<Batch> query, int purchaseId, CancellationToken ct = default)
	{
		await query
			.Where(b => b.PurchaseId == purchaseId)
			.ExecuteDeleteAsync(ct);
	}

	public static async Task<List<Batch>> GetActiveBatchesAsync(this IQueryable<Batch> query, string? expiryFilterType = null, CancellationToken ct = default)
	{
		var q = query.Where(b => b.Status == Status.Active);

		var filter = expiryFilterType ?? "live";

		var today = DateTime.UtcNow.Date;
		var currentMonthDate = new DateTime(today.Year, today.Month, 1);
		var currentMonthStr = currentMonthDate.ExpiryFormat();

		q = filter switch
		{
			"expired" => q.Where(b => 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) < 0),
			"willexpirein1" => q.Where(b => 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthDate.AddMonths(1).ExpiryFormat()) <= 0 && 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) >= 0),
			"willexpirein2" => q.Where(b => 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthDate.AddMonths(2).ExpiryFormat()) <= 0 && 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) >= 0),
			"willexpirein3" => q.Where(b => 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthDate.AddMonths(3).ExpiryFormat()) < 0 && 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) > 0),
			"willexpirein6" => q.Where(b => 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthDate.AddMonths(6).ExpiryFormat()) < 0 && 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) > 0),
			_ => q.Where(b => 
				string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) >= 0)
		};

		return await q.OrderBy(b => b.MedicineId).ToListAsync(ct);
	}

	public static async Task<bool> HasBatchesByMedicineAsync(this IQueryable<Batch> query, int medicineId, CancellationToken ct = default)
	{
		return await query.AnyAsync(b => b.MedicineId == medicineId, ct);
	}
}
