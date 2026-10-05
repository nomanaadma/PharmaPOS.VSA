using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Requests;

namespace PharmaPOS.Application.Features.PaymentMethods.UpdatePaymentMethod;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.Edit)]
public record UpdatePaymentMethodCommand(int Id, PaymentMethodRequest Request) : IRequest<ErrorOr<Updated>>;
