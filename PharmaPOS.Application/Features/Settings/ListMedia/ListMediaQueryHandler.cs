using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.MediaAggregate;

using PharmaPOS.Application.Features.Settings.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Settings.ListMedia;

public class ListMediaQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListMediaQuery, List<Media>>
{
	public async Task<List<Media>> Handle(ListMediaQuery query, CancellationToken ct)
	{
		return await context.Media.OrderBy(m => m.CreatedDate).ToListAsync(ct);
	}
}

