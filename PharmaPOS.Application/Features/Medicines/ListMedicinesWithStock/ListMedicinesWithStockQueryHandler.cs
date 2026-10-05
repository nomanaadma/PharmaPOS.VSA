using Mapster;
using MediatR;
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
		var medicinesWithStock = await context.GetMedicinesWithStockAsync(ct); 
		
		var categoryIds = medicinesWithStock.Select(msr => msr.medicine.CategoryId).Distinct().ToList();
		var categoriesNames = await context.Categories.GetNamesByIdsAsync(categoryIds, ct);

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

