using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Stock.UpdateStock;

[AuthorizeCommand(Permissions = Permissions.Stock.View)]
public record UpdateStockCommand(int Id, int MedicineId, decimal Available) : IRequest<ErrorOr<Updated>>;
