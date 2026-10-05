using Microsoft.EntityFrameworkCore;
using PharmaPOS.Domain.MedicineAggregate;

using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Shared.Enums;

namespace PharmaPOS.Application.Features.Medicines.Common;

public static class MedicineQueryExtensions
{
	public static async Task<Dictionary<int, string>> GetMedicineNamesByIdsAsync(this IQueryable<Medicine> query, List<int> medicineIds, CancellationToken ct = default)
	{
		return await query
			.Where(m => medicineIds.Contains(m.Id))
			.ToDictionaryAsync(m => m.Id, m => m.Name, ct);
	}

	public static async Task<List<(Medicine medicine, decimal liveStock)>> GetMedicinesWithStockAsync(this ApplicationDbContext context, CancellationToken ct = default)
	{
		var currentMonth = DateTime.UtcNow.ToString("yyyyMM");

		var medicines = await context.Medicines
			.OrderByDescending(m => m.CreatedDate)
			.Select(m => new {
				medicine = m,
				liveStock = context.Batches
					.Where(b => b.MedicineId == m.Id)
					.Where(b => b.Status == Status.Active && string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonth) >= 0)
					.Sum(b => (decimal?)(b.Pricing.Qty - b.Sold)) ?? 0m
			})
			.ToListAsync(ct);

		return medicines
			.Select(x => (x.medicine, x.liveStock))
			.ToList();
	}

	public static async Task<List<MedicineSearchResult>> SearchMedicinesAsync(this IQueryable<Medicine> query, string term, int take = 10, CancellationToken ct = default)
	{
		return await query
			.Where(m => EF.Functions.ILike(m.Name, $"%{term}%"))
			.Take(take)
			.Select(m => new MedicineSearchResult
			(
				m.Id,
				m.Name,
				m.Generic
			))
			.ToListAsync(ct);
	}
}
