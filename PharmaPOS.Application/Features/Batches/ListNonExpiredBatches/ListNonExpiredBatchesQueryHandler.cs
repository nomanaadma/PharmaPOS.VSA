using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.BatchAggregate;

using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.Common.Enums;

namespace PharmaPOS.Application.Features.Batches.ListNonExpiredBatches;

public class ListNonExpiredBatchesQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListNonExpiredBatchesQuery, List<Batch>>
{
	public async Task<List<Batch>> Handle(ListNonExpiredBatchesQuery query, CancellationToken ct)
	{
		var currentMonth = DateTime.UtcNow.ExpiryFormat();
		return await context.Batches
			.Where(b => b.MedicineId == query.MedicineId)
			.Where(b => string.Compare(b.Expiry.Substring(3, 4) + b.Expiry.Substring(0, 2), currentMonth) >= 0)
			.Where(b => (b.Pricing.Qty - b.Sold) > 0)
			.Where(b => b.Status == Status.Active)
			.OrderBy(b => b.Expiry)
			.ToListAsync(ct);
	}
}





