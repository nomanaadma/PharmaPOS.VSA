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
}
