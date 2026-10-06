using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Purchases.Common;


namespace PharmaPOS.Application.Features.Purchases.UpdatePurchase;

[AuthorizeCommand(Permissions = Permissions.Purchase.Edit)]
public record UpdatePurchaseCommand(int Id, PurchaseRequest Request) : IRequest<ErrorOr<Updated>>;



