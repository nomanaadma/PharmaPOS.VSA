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
}
