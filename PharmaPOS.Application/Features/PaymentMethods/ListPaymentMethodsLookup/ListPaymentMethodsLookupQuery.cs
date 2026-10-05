using MediatR;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethodsLookup;

public record ListPaymentMethodsLookupQuery : IRequest<IEnumerable<LookupItem>>;
