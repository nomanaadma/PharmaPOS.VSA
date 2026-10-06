using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.PaymentMethods.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Customers.Common;

using PharmaPOS.Domain.BillingAggregate;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Application.Features.Batches.Common;
using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Features.Medicines.Common;

namespace PharmaPOS.Application.Features.Billings.GetBill;

public class GetBillQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetBillQuery, ErrorOr<BillResponse>>
{
	public async Task<ErrorOr<BillResponse>> Handle(GetBillQuery query, CancellationToken ct)
	{
		var bill = await context.Bills.GetBillWithItemsAsync(query.Id, ct);
		
		if (bill == null)
			return CommonErrors<Bill>.NotFound(query.Id);
		
		var batchIds = bill.Items.Select(i => i.BatchId).Distinct().ToList();
		var batchesById = await context.Batches.GetBatchByIdsAsync(batchIds, ct); 

		var medicineIds = bill.Items.Select(b => b.MedicineId).Distinct().ToList();
		var medicineNames = await context.Medicines.GetMedicineNamesByIdsAsync(medicineIds, ct);

		var paymentMethodName = await context.PaymentMethods
			.Where(pm => pm.Id == bill.MethodId)
			.Select(pm => pm.Name)
			.FirstOrDefaultAsync(ct) ?? "Unknown";
		
		var billResponse = bill.Adapt<BillResponse>();
		
		billResponse.PaymentMethodName = paymentMethodName;
		
		foreach (var item in billResponse.Items)
		{
			item.MedicineName = medicineNames.GetValueOrDefault(item.MedicineId, "");

			batchesById.TryGetValue(item.BatchId, out var batch);

			item.BatchName = batch?.BatchName ?? "";
			item.Expiry = batch?.Expiry ?? "";
		}
		
		return billResponse;
	}
}






