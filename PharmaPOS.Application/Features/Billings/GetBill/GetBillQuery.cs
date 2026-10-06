using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Billings.Common;


namespace PharmaPOS.Application.Features.Billings.GetBill;

[AuthorizeCommand(Permissions = Permissions.Billing.View)]
public record GetBillQuery(int Id) : IRequest<ErrorOr<BillResponse>>;



