using MediatR;
using Microsoft.EntityFrameworkCore;

using PharmaPOS.Application.Persistence;

using PharmaPOS.Application.Features.Reports.Common;
using PharmaPOS.Domain.Common.Enums;


namespace PharmaPOS.Application.Features.Reports.GetIncomeExpenseReport;

public class GetIncomeExpenseReportQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetIncomeExpenseReportQuery, StatsReportResponse>
{
	public async Task<StatsReportResponse> Handle(GetIncomeExpenseReportQuery query, CancellationToken ct)
	{
		var start = query.Request.Start;
		var end = query.Request.End;
		var medicineId = query.Request.MedicineId;
		var medicineName = query.Request.MedicineName;
		
		if (start.HasValue && end.HasValue)
		{
			start = start.Value.Date;
			end = end.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
		}
		else
		{
			start = DateTime.Today.AddMonths(-1);
			end = DateTime.Today.AddHours(23).AddMinutes(59).AddSeconds(59);
		}

		var medicineStats = await context.Bills
			.Where(b =>
				b.Date >= start.Value &&
				b.Date <= end.Value)
			.SelectMany(b => b.Items)
			.Where(bi => medicineId == null || bi.MedicineId == medicineId)
			.GroupBy(bi => 1)
			.Select(g => new
			{
				SalesAmount = g.Sum(bi => (decimal?)bi.Pricing.Price) ?? 0m,
				Quantity = g.Sum(bi => (decimal?)bi.Pricing.Qty) ?? 0m,
				TaxAmount = g.Sum(bi => (decimal?)bi.Pricing.TaxPrice) ?? 0m,
				DiscountAmount = g.Sum(bi => (decimal?)bi.Pricing.DiscountValue) ?? 0m
			})
			.FirstOrDefaultAsync(ct);

		decimal purchaseAmount;
		var salesQty = 0m;

		if (medicineId > 0)
		{
			purchaseAmount = await context.Batches
				.Where(b => b.Status == Status.Active && b.MedicineId == medicineId)
				.SumAsync(b => b.Pricing.Qty > 0
					? (decimal?)((b.Pricing.Price / b.Pricing.Qty) * b.Sold)
					: 0m, ct) ?? 0m;

			salesQty = medicineStats?.Quantity ?? 0m;
		}
		else
		{
			purchaseAmount = await context.Purchases
				.Where(p => p.Date >= start.Value && p.Date <= end.Value)
				.Join(context.Batches,
					purchase => purchase.Id,
					batch => batch.PurchaseId,
					(purchase, batch) => batch)
				.Where(b => b.Sold > 0 && b.Pricing.Qty > 0)
				.SumAsync(b => (decimal?)((b.Pricing.Price / b.Pricing.Qty) * b.Sold), ct) ?? 0m;
		}

		var salesAmount = medicineStats?.SalesAmount ?? 0m;
		var taxAmount = medicineStats?.TaxAmount ?? 0m;
		var discountAmount = medicineStats?.DiscountAmount ?? 0m;
		
		var profit = salesAmount - purchaseAmount;
		
		if (salesAmount == 0 && profit < 0 && Math.Abs(profit) == purchaseAmount)
		{
			profit = 0;
		}

		return new StatsReportResponse
		(
			StartDate: start.Value,
			EndDate: end.Value,
			MedicineId: medicineId,
			MedicineName: medicineName,
			SalesAmount: salesAmount,
			PurchaseAmount: purchaseAmount,
			Quantity: salesQty,
			TaxAmount: taxAmount,
			DiscountAmount: discountAmount,
			Profit: profit
		);
	}
}






