using MediatR;
using PharmaPOS.Application.Authorization;

using PharmaPOS.Application.Features.PaymentMethods.Common;


namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethods;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.List)]
public record ListPaymentMethodsQuery : IRequest<List<PaymentMethodResponse>>;




