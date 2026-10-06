using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Medicines.Common;


namespace PharmaPOS.Application.Features.Medicines.CreateMedicine;

[AuthorizeCommand(Permissions = Permissions.Medicine.Add)]
public record CreateMedicineCommand(MedicineRequest Request) : IRequest<ErrorOr<Created>>;




