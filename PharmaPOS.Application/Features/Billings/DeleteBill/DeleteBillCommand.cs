using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Billings.DeleteBill;

[AuthorizeCommand(Permissions = Permissions.Billing.Delete)]
public record DeleteBillCommand(int Id) : IRequest<ErrorOr<Deleted>>;
