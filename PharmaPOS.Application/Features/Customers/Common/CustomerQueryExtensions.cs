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

	public static async Task<List<CustomerSearchResult>> SearchCustomersAsync(this IQueryable<Customer> query, string term, int take = 7, CancellationToken ct = default)
	{
		return await query
			.Where(c => EF.Functions.ILike(c.FirstName, $"%{term}%") ||
			            EF.Functions.ILike(c.LastName, $"%{term}%") ||
			            (c.Mobile != null && EF.Functions.ILike(c.Mobile, $"%{term}%")))
			.Take(take)
			.Select(c => new CustomerSearchResult(
				c.Id,
				c.FirstName + " " + c.LastName,
				c.Email,
				c.Mobile
			))
			.ToListAsync(ct);
	}

	public static async Task<Customer?> FindByEmailOrPhoneAsync(this IQueryable<Customer> query, string? email, string? phone, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phone))
			return null;

		return await query
			.FirstOrDefaultAsync(c => 
				(!string.IsNullOrWhiteSpace(email) && c.Email == email) || 
				(!string.IsNullOrWhiteSpace(phone) && c.Mobile == phone), ct);
	}
}
