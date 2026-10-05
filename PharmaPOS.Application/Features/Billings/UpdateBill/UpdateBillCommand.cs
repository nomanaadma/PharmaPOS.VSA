using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Requests;

namespace PharmaPOS.Application.Features.Billings.UpdateBill;

[AuthorizeCommand(Permissions = Permissions.Billing.Edit)]
public record UpdateBillCommand(int Id, BillingRequest Request) : IRequest<ErrorOr<Updated>>;
