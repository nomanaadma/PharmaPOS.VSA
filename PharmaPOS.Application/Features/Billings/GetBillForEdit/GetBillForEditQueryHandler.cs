using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Application.Features.Customers.Common;

using PharmaPOS.Domain.BillingAggregate;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Application.Features.Batches.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Domain.Common.Enums;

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

		var currentMonth = DateTime.UtcNow.ExpiryFormat();
		var activeBatches = await context.Batches
			.Where(b => medicineIds.Contains(b.MedicineId))
			.Where(b => string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonth) >= 0)
			.Where(b => b.Status == Status.Active)
			.ToListAsync(ct);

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










