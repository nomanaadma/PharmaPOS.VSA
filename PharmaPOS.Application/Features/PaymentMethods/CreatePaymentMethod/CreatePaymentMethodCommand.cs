using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Requests;

namespace PharmaPOS.Application.Features.PaymentMethods.CreatePaymentMethod;

[AuthorizeCommand(Permissions = Permissions.PaymentMethod.Add)]
public record CreatePaymentMethodCommand(PaymentMethodRequest Request) : IRequest<ErrorOr<Created>>;
