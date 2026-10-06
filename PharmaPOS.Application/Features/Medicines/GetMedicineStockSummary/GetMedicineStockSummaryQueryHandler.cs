using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Shared.Enums;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Application.Features.Batches.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Medicines.Common;

namespace PharmaPOS.Application.Features.Medicines.GetMedicineStockSummary;

public class GetMedicineStockSummaryQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetMedicineStockSummaryQuery, (IEnumerable<BatchResponse> liveBatches, IEnumerable<BatchResponse> badBatches)>
{
	public async Task<(IEnumerable<BatchResponse> liveBatches, IEnumerable<BatchResponse> badBatches)> Handle(GetMedicineStockSummaryQuery query, CancellationToken ct)
	{
		var today = DateTime.UtcNow.Date;
		var currentMonthStr = new DateTime(today.Year, today.Month, 1).ExpiryFormat();

		var batchesQuery = await context.Batches
			.Where(b => b.MedicineId == query.MedicineId)
			.Where(b => b.Status == Status.Active)
			.OrderBy(b => b.MedicineId)
			.Include(batch => batch.Pricing)
			.ToListAsync(ct);
		
		var batchesResponse = batchesQuery.Adapt<List<BatchResponse>>();
		
		// Fetch medicine names for display
		var medicineIds = batchesResponse.Select(b => b.MedicineId).Distinct().ToList();
		var medicineNames = await context.Medicines.GetMedicineNamesByIdsAsync(medicineIds, ct);
		
		batchesResponse = batchesResponse
			.Select(br => br with { Name = medicineNames.GetValueOrDefault(br.MedicineId, "") })
			.ToList();
		
		var liveBatches = batchesResponse.Where(b => 
				string.CompareOrdinal(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) >= 0);
		
		var badBatches = batchesResponse.Where(b => 
				string.CompareOrdinal(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonthStr) < 0)
			.Where(b => b.Qty > b.Sold);

		return (liveBatches, badBatches);
	}
}





