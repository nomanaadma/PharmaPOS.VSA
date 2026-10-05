using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Requests;

namespace PharmaPOS.Application.Features.Billings.CreateBill;

[AuthorizeCommand(Permissions = Permissions.Billing.Add)]
public record CreateBillCommand(BillingRequest Request) : IRequest<ErrorOr<int>>;
