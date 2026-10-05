using MediatR;
using PharmaPOS.Domain.BatchAggregate;

namespace PharmaPOS.Application.Features.Batches.ListNonExpiredBatches;

public record ListNonExpiredBatchesQuery(int MedicineId) : IRequest<List<Batch>>;
