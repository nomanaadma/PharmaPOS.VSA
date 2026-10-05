using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.PaymentMethods.DeletePaymentMethod;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.Delete)]
public record DeletePaymentMethodCommand(int Id) : IRequest<ErrorOr<Deleted>>;
