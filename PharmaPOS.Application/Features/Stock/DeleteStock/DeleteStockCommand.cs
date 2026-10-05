using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Stock.DeleteStock;

[AuthorizeCommand(Permissions = Permissions.Stock.Delete)]
public record DeleteStockCommand(int Id) : IRequest<ErrorOr<Deleted>>;
