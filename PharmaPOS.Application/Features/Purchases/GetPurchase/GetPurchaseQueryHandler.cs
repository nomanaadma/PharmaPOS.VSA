using ErrorOr;
using Mapster;
using MediatR;


using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.PurchaseAggregate;
using PharmaPOS.Domain.SupplierAggregate;
using PharmaPOS.Application.Features.Batches.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Features.Purchases.Common;

namespace PharmaPOS.Application.Features.Purchases.GetPurchase;

public class GetPurchaseQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetPurchaseQuery, ErrorOr<PurchaseResponse>>
{
	public async Task<ErrorOr<PurchaseResponse>> Handle(GetPurchaseQuery query, CancellationToken ct)
	{
		var purchase = await context.Purchases.FindAsync([query.Id], ct);
		if (purchase == null)
			return CommonErrors<Purchase>.NotFound(query.Id);
		
		var supplier = await context.Suppliers.FindAsync([purchase.SupplierId], ct);
		if(supplier == null)
			return CommonErrors<Supplier>.NotFound(query.Id);
		
		var batches = await context.Batches.GetBatchesByPurchaseIdAsync(query.Id, ct);

		var purchaseItems = batches.Adapt<List<PurchaseItemResponse>>(); 

		var medicineIds = purchaseItems.Select(b => b.MedicineId).Distinct().ToList();

		var medicineNames = await context.Medicines.GetMedicineNamesByIdsAsync(medicineIds, ct);

		foreach (var purchaseItem in purchaseItems)
		{
			var name = medicineNames.GetValueOrDefault(purchaseItem.MedicineId, "");
			purchaseItem.Name = name;
		}

		var purchaseResponse = purchase.Adapt<PurchaseResponse>() with
		{
			Items = purchaseItems,
			SupplierName = supplier.Name,
			SupplierEmail = supplier.Email,
			SupplierPhone = supplier.Phone,
			Supplier = supplier.Id
		};

		return purchaseResponse;
	}
}









