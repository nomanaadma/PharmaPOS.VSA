using Microsoft.EntityFrameworkCore;
using PharmaPOS.Domain.MedicineAggregate;

using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Shared.Enums;

namespace PharmaPOS.Application.Features.Medicines.Common;

public static class MedicineQueryExtensions
{
	public static async Task<Dictionary<int, string>> GetMedicineNamesByIdsAsync(this IQueryable<Medicine> query, List<int> medicineIds, CancellationToken ct = default)
	{
		return await query
			.Where(m => medicineIds.Contains(m.Id))
			.ToDictionaryAsync(m => m.Id, m => m.Name, ct);
	}
}
