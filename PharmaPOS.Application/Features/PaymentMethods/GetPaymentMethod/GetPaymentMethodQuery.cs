using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.PaymentMethods.GetPaymentMethod;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.Edit)]
public record GetPaymentMethodQuery(int Id) : IRequest<ErrorOr<PaymentMethodResponse>>;
