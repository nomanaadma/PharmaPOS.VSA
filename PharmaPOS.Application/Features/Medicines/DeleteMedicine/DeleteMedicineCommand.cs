using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Medicines.DeleteMedicine;

[AuthorizeCommand(Permissions = Permissions.Medicine.Delete)]
public record DeleteMedicineCommand(int Id) : IRequest<ErrorOr<Deleted>>;
