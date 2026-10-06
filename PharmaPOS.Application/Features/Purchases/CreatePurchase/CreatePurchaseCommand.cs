using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Purchases.Common;


namespace PharmaPOS.Application.Features.Purchases.CreatePurchase;

[AuthorizeCommand(Permissions = Permissions.Purchase.Add)]
public record CreatePurchaseCommand(PurchaseRequest Request) : IRequest<ErrorOr<Created>>;



