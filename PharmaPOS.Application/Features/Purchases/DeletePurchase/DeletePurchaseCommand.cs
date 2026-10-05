using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Purchases.DeletePurchase;

[AuthorizeCommand(Permissions = Permissions.Purchase.Delete)]
public record DeletePurchaseCommand(int Id) : IRequest<ErrorOr<Deleted>>;
