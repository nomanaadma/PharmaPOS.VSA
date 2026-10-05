using Microsoft.EntityFrameworkCore;
using PharmaPOS.Domain.MediaAggregate;

namespace PharmaPOS.Application.Features.Settings.Common;

public static class MediaQueryExtensions
{
	public static async Task<List<Media>> GetMediaListAsync(this IQueryable<Media> query, CancellationToken ct = default)
	{
		return await query.OrderBy(m => m.CreatedDate).ToListAsync(ct);
	}

	public static async Task<Media?> GetByIdAndFilenameAsync(this IQueryable<Media> query, int id, string filename, CancellationToken ct = default)
	{
		return await query.FirstOrDefaultAsync(m => m.Id == id && m.Filename == filename, ct);
	}
}
