using Microsoft.EntityFrameworkCore;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.CategoryAggregate;

namespace PharmaPOS.Application.Features.Categories.Common;

public static class CategoryQueryExtensions
{
    public static async Task<bool> ExistsByNameAsync(
        this IQueryable<Category> query, string name, int? excludeId = null, CancellationToken ct = default)
    {
        return await query.AnyAsync(c => c.Name == name && (!excludeId.HasValue || c.Id != excludeId.Value), ct);
    }
    
    public static async Task<List<LookupItem>> GetLookupListAsync(
	    this IQueryable<Category> query, CancellationToken ct = default)
    {
	    return await query
		    .OrderBy(c => c.Name)
		    .Select(c => new LookupItem(c.Id.ToString(), c.Name))
		    .ToListAsync(ct);
    }
    

    public static async Task<string?> GetNameByIdAsync(
        this IQueryable<Category> query, int id, CancellationToken ct = default)
    {
        return await query
            .Where(c => c.Id == id)
            .Select(c => c.Name)
            .FirstOrDefaultAsync(ct);
    }

    public static async Task<Dictionary<int, string>> GetNamesByIdsAsync(
        this IQueryable<Category> query, List<int> categoryIds, CancellationToken ct = default)
    {
        return await query
            .Where(c => categoryIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name, ct);
    }
}
