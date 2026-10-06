using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Application.Features.Customers.Common;


using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.Common.Enums;

namespace PharmaPOS.Application.Features.Stock.ListStock;

using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Features.Billings.Common;

public class ListStockQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListStockQuery, List<BatchResponse>>
{
	public async Task<List<BatchResponse>> Handle(ListStockQuery query, CancellationToken ct)
	{
		var q = context.Batches.Where(b => b.Status == Status.Active);

		var filter = query.Type ?? "live";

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

		var batches = await q.OrderBy(b => b.MedicineId).ToListAsync(ct);
		var batchIds = batches.Select(b => b.Id).ToList();
		
		var medicineIds = batches.Select(b => b.MedicineId).Distinct().ToList();
		var medicineNames = await context.Medicines.GetMedicineNamesByIdsAsync(medicineIds, ct);
		
		var billItems = await context.BillItems
			.Where(bi => batchIds.Contains(bi.BatchId))
			.ToListAsync(ct);	
		
		return batches.Select(b =>
		{
			var unitSalePrice = 0m;
			var totalSales = 0m;
			var profit = 0m;
			
			var unitPurchasePrice = Math.Round(b.Pricing.Price / b.Pricing.Qty, 2);
			var totalPurchase = Math.Round(unitPurchasePrice * b.Sold, 2);

			var batchBillItems = billItems.Where(bi => bi.BatchId == b.Id).Where(bi => bi.MedicineId == b.MedicineId).ToList();

			var medicineSalePrice = 0m;
			var medicineSaleQty = 0m;
			
			foreach (var billItem in batchBillItems)
			{
				medicineSalePrice += billItem.Pricing.Price;
				medicineSaleQty += billItem.Pricing.Qty;
			}

			if (medicineSalePrice != 0 && medicineSaleQty != 0)
			{
				unitSalePrice += Math.Round(medicineSalePrice / medicineSaleQty, 2);
				totalSales += Math.Round(unitSalePrice * b.Sold, 2);
				profit += Math.Round(totalSales - totalPurchase, 2);
			}
			
			return new BatchResponse(
				Id: b.Id,
				MedicineId: b.MedicineId,
				PurchaseId: b.PurchaseId,
				Name: medicineNames.GetValueOrDefault(b.MedicineId, ""),
				Batch: b.BatchName,
				Expiry: b.Expiry,
				PurchasePrice: unitPurchasePrice,
				SalePrice: unitSalePrice,
				TotalPurchase: totalPurchase,
				TotalSales: totalSales,
				Profit: profit,
				Qty: b.Pricing.Qty,
				Sold: b.Sold,
				Available: b.Pricing.Qty - b.Sold
			);
			
		}).ToList();
	}
}







