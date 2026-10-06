using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Application.Helpers;
using PharmaPOS.Contracts.Requests;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.BillingAggregate;

namespace PharmaPOS.Application.Features.Billings.Common;

public static class BillQueryExtensions
{
	public static async Task<Bill?> GetBillWithItemsAsync(this IQueryable<Bill> query, int id, CancellationToken ct = default)
	{
		return await query
			.Include(b => b.Items)
			.FirstOrDefaultAsync(b => b.Id == id, ct);
	}

	public static async Task<bool> HasBillsByCustomerAsync(this IQueryable<Bill> query, int customerId, CancellationToken ct = default)
	{
		return await query.AnyAsync(b => b.CustomerId == customerId, ct);
	}
}
