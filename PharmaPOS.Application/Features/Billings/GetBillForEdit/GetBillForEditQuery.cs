using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Billings.Common;


namespace PharmaPOS.Application.Features.Billings.GetBillForEdit;

[AuthorizeCommand(Permissions = Permissions.Billing.Edit)]
public record GetBillForEditQuery(int Id) : IRequest<ErrorOr<BillEditResponse>>;



