using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.BatchAggregate;

using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Batches.ListNonExpiredBatches;

public class ListNonExpiredBatchesQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListNonExpiredBatchesQuery, List<Batch>>
{
	public async Task<List<Batch>> Handle(ListNonExpiredBatchesQuery query, CancellationToken ct)
	{
		return await context.Batches.GetNonExpiredBatchesAsync(query.MedicineId, ct);
	}
}


