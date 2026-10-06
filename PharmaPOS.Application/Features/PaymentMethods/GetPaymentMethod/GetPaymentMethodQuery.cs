using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

using PharmaPOS.Application.Features.PaymentMethods.Common;


namespace PharmaPOS.Application.Features.PaymentMethods.GetPaymentMethod;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.Edit)]
public record GetPaymentMethodQuery(int Id) : IRequest<ErrorOr<PaymentMethodResponse>>;




