using MediatR;

using PharmaPOS.Application.Common.Models;


namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethodsLookup;

public record ListPaymentMethodsLookupQuery : IRequest<IEnumerable<LookupItem>>;




