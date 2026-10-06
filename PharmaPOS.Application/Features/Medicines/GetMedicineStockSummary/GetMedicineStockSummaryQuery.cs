using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Batches.Common;


namespace PharmaPOS.Application.Features.Medicines.GetMedicineStockSummary;

[AuthorizeCommand(Permissions = Permissions.Medicine.View)]
public record GetMedicineStockSummaryQuery(int MedicineId) : IRequest<(IEnumerable<BatchResponse> liveBatches, IEnumerable<BatchResponse> badBatches)>;




