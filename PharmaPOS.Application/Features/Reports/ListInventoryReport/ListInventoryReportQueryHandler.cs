using MediatR;
using PharmaPOS.Application.Extensions;
using Microsoft.EntityFrameworkCore;

using PharmaPOS.Application.Persistence;

using PharmaPOS.Application.Features.Reports.Common;
using PharmaPOS.Domain.Common.Enums;


namespace PharmaPOS.Application.Features.Reports.ListInventoryReport;

public class ListInventoryReportQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListInventoryReportQuery, List<InventoryReportResponse>>
{
	public async Task<List<InventoryReportResponse>> Handle(ListInventoryReportQuery query, CancellationToken ct)
	{
		var currentMonth = DateTime.UtcNow.ExpiryFormat();
		
		var inventoryReport = await context.Medicines
			.OrderByDescending(m => m.Id)
			.Select(m => new InventoryReportResponse
			(
				m.Id,
				m.Name,
				m.ReOrderLevel,
				m.MinLevel,
				context.Batches
					.Where(b => b.MedicineId == m.Id)
					.Where(b => b.Pricing.Qty > 0)
					.Sum(b => (decimal?)((b.Pricing.Price / b.Pricing.Qty) * b.Sold)) ?? 0,

				context.BillItems
					.Where(bi => bi.MedicineId == m.Id)
					.Sum(bi => (decimal?)bi.Pricing.Price) ?? 0,

				context.Batches
					.Where(b => b.MedicineId == m.Id)
					.Where(b => b.Status == Status.Active &&
					            string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonth) >= 0)
					.Sum(b => (decimal?)(b.Pricing.Qty - b.Sold)) ?? 0
			))
			.ToListAsync(ct);

		foreach (var report in inventoryReport)
		{
			report.Profit = report.TotalSales - report.TotalPurchase;
		}
		
		return inventoryReport;
	}
}






