using Microsoft.EntityFrameworkCore;
using PharmaPOS.Domain.SettingAggregate;

namespace PharmaPOS.Application.Features.Settings.Common;

public static class SettingQueryExtensions
{
	public static async Task<Setting?> GetRawSettingsAsync(this IQueryable<Setting> query, CancellationToken ct = default)
	{
		return await query.FirstOrDefaultAsync(ct);
	}
	
}

