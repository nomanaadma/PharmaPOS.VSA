using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Application.Features.Categories.Common;
using PharmaPOS.Application.Features.Medicines.Common;

namespace PharmaPOS.Application.Features.Medicines.ListMedicinesWithStock;

public class ListMedicinesWithStockQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListMedicinesWithStockQuery, List<MedicineResponse>>
{
	public async Task<List<MedicineResponse>> Handle(ListMedicinesWithStockQuery query, CancellationToken ct)
	{
		var currentMonth = DateTime.UtcNow.ToString("yyyyMM");

		var medicines = await context.Medicines
			.OrderByDescending(m => m.CreatedDate)
			.Select(m => new {
				medicine = m,
				liveStock = context.Batches
					.Where(b => b.MedicineId == m.Id)
					.Where(b => b.Status == PharmaPOS.Shared.Enums.Status.Active && string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonth) >= 0)
					.Sum(b => (decimal?)(b.Pricing.Qty - b.Sold)) ?? 0m
			})
			.ToListAsync(ct);

		var medicinesWithStock = medicines
			.Select(x => (x.medicine, x.liveStock))
			.ToList();
		
		var categoryIds = medicinesWithStock.Select(msr => msr.medicine.CategoryId).Distinct().ToList();
		var categoriesNames = await context.Categories
			.Where(c => categoryIds.Contains(c.Id))
			.ToDictionaryAsync(c => c.Id, c => c.Name, ct);

		var medicinesResponse = new List<MedicineResponse>();

		foreach (var (medicine, liveStock) in medicinesWithStock)
		{
			var categoryName = categoriesNames.GetValueOrDefault(medicine.CategoryId, "");
			var responseResponse = medicine.Adapt<MedicineResponse>() with
			{
				CategoryName = categoryName,
				LiveStock = liveStock
			};
			
			medicinesResponse.Add(responseResponse);
		}

		return medicinesResponse;
	}
}

