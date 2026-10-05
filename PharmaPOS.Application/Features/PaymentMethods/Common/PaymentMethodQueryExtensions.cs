using Microsoft.EntityFrameworkCore;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.PaymentMethodAggregate;
using PharmaPOS.Shared.Enums;

namespace PharmaPOS.Application.Features.PaymentMethods.Common;

public static class PaymentMethodQueryExtensions
{
    public static async Task<bool> ExistsByNameAsync(
        this IQueryable<PaymentMethod> query, string name, int? excludeId = null, CancellationToken ct = default)
    {
        return await query.AnyAsync(p => p.Name == name && (!excludeId.HasValue || p.Id != excludeId.Value), ct);
    }

    public static async Task<List<LookupItem>> GetActiveLookupListAsync(
        this IQueryable<PaymentMethod> query, CancellationToken ct = default)
    {
        return await query
            .Where(pm => pm.Status == Status.Active)
            .Select(pm => new LookupItem(pm.Id.ToString(), pm.Name))
            .ToListAsync(ct);
    }

    public static async Task<string> GetMethodNameByIdAsync(
        this IQueryable<PaymentMethod> query, int id, CancellationToken ct = default)
    {
        return await query
            .Where(pm => pm.Id == id)
            .Select(pm => pm.Name)
            .FirstOrDefaultAsync(ct) ?? "Unknown";
    }
}
