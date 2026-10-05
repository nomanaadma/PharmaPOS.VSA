using ErrorOr;
using Mapster;
using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.BillingAggregate;
using PharmaPOS.Domain.Common.Errors;

using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Billings.GetBillForEdit;

public class GetBillForEditQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetBillForEditQuery, ErrorOr<BillEditResponse>>
{
	public async Task<ErrorOr<BillEditResponse>> Handle(GetBillForEditQuery query, CancellationToken ct)
	{
		var bill = await context.Bills.GetBillWithItemsAsync(query.Id, ct);

		if (bill == null)
			return CommonErrors<Bill>.NotFound(query.Id);

		var medicineIds = bill.Items.Select(i => i.MedicineId).Distinct().ToList();
		var medicineNames = await context.Medicines.GetMedicineNamesByIdsAsync(medicineIds, ct);
		
		var itemBatchIds = bill.Items.Select(i => i.BatchId).Distinct().ToList();

		var activeBatches = await context.Batches.GetNonExpiredBatchesAsync(medicineIds, ct);

		// Also include the item's own batch even if expired/inactive
		var missingBatchIds = itemBatchIds.Except(activeBatches.Select(b => b.Id)).ToList();
		if (missingBatchIds.Count > 0)
		{
			var extraBatches = (await context.Batches.GetBatchByIdsAsync(missingBatchIds, ct)).Values.ToList();
			activeBatches.AddRange(extraBatches);
		}

		var batchesByMedicine = activeBatches
			.GroupBy(b => b.MedicineId)
			.ToDictionary(g => g.Key, g => g.ToList());
		
		var billEditResponse = bill.Adapt<BillEditResponse>();
		
		foreach (var item in billEditResponse.Items)
		{
			item.MedicineName = medicineNames.GetValueOrDefault(item.MedicineId, "");
			
			batchesByMedicine.TryGetValue(item.MedicineId, out var batches);
			var batch = batches?.FirstOrDefault(b => b.Id == item.BatchId);

			item.BatchName = batch?.BatchName ?? "";
			item.Expiry = batch?.Expiry ?? "";
			item.Batches = batches?.Adapt<IReadOnlyCollection<BillEditBatchDto>>() ?? [];
		}
		
		return billEditResponse;
	}
}





