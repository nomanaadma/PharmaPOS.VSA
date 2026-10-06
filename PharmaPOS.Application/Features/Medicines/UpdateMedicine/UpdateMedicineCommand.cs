using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Medicines.Common;

namespace PharmaPOS.Application.Features.Medicines.UpdateMedicine;

[AuthorizeCommand(Permissions = Permissions.Medicine.Edit)]
public record UpdateMedicineCommand(int Id, MedicineRequest Request) : IRequest<ErrorOr<Updated>>;




