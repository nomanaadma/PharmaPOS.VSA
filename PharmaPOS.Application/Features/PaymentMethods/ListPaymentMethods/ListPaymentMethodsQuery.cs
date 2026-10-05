using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethods;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.List)]
public record ListPaymentMethodsQuery : IRequest<List<PaymentMethodResponse>>;
