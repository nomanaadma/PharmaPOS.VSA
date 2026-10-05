using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Purchases.GetPurchase;

[AuthorizeCommand(Permissions = Permissions.Purchase.View)]
public record GetPurchaseQuery(int Id) : IRequest<ErrorOr<PurchaseResponse>>;
