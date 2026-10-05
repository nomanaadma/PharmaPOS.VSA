using MediatR;
using PharmaPOS.Domain.BatchAggregate;

namespace PharmaPOS.Application.Features.Batches.GetBatch;

public record GetBatchQuery(int MedicineId, int BatchId) : IRequest<Batch?>;
