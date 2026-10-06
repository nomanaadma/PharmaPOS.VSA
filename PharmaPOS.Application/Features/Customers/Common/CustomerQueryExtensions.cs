using Microsoft.EntityFrameworkCore;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.CustomerAggregate;

namespace PharmaPOS.Application.Features.Customers.Common;

public static class CustomerQueryExtensions
{
	public static async Task<bool> ExistsByEmailAsync(this IQueryable<Customer> query, string email, int? excludeId = null, CancellationToken ct = default)
	{
		return await query.AnyAsync(c => c.Email == email && (!excludeId.HasValue || c.Id != excludeId.Value), ct);
	}
}
