using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Batches.Common;


namespace PharmaPOS.Application.Features.Stock.ListStock;

[AuthorizeCommand(Permissions = Permissions.Stock.View)]
public record ListStockQuery(string? Type) : IRequest<List<BatchResponse>>;




