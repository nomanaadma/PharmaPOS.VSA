using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.BatchAggregate;

using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Batches.GetBatch;

public class GetBatchQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetBatchQuery, Batch?>
{
	public async Task<Batch?> Handle(GetBatchQuery query, CancellationToken ct)
	{
		return await context.Batches.GetBatchAsync(query.MedicineId, query.BatchId, ct);
	}
}


