using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Billings.Common;


namespace PharmaPOS.Application.Features.Billings.UpdateBill;

[AuthorizeCommand(Permissions = Permissions.Billing.Edit)]
public record UpdateBillCommand(int Id, BillingRequest Request) : IRequest<ErrorOr<Updated>>;



