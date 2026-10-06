using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Medicines.Common;


namespace PharmaPOS.Application.Features.Medicines.GetMedicine;

[AuthorizeCommand(Permissions = Permissions.Medicine.View)]
public record GetMedicineQuery(int Id) : IRequest<ErrorOr<MedicineResponse>>;




