using Microsoft.EntityFrameworkCore;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.SupplierAggregate;

namespace PharmaPOS.Application.Features.Suppliers.Common;

public static class SupplierQueryExtensions
{
	public static async Task<bool> ExistsByEmailAsync(this IQueryable<Supplier> query, string email, int? excludeId = null, CancellationToken ct = default)
	{
		return await query.AnyAsync(s => s.Email == email && (!excludeId.HasValue || s.Id != excludeId.Value), ct);
	}
}
