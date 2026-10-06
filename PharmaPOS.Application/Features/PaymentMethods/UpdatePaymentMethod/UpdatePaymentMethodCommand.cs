using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

using PharmaPOS.Application.Features.PaymentMethods.Common;


namespace PharmaPOS.Application.Features.PaymentMethods.UpdatePaymentMethod;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.Edit)]
public record UpdatePaymentMethodCommand(int Id, PaymentMethodRequest Request) : IRequest<ErrorOr<Updated>>;




