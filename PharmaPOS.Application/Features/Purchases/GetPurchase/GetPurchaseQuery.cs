using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Purchases.Common;


namespace PharmaPOS.Application.Features.Purchases.GetPurchase;

[AuthorizeCommand(Permissions = Permissions.Purchase.View)]
public record GetPurchaseQuery(int Id) : IRequest<ErrorOr<PurchaseResponse>>;



