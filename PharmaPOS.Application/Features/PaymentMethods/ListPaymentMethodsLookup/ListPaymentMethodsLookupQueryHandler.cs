using MediatR;
using PharmaPOS.Application.Features.PaymentMethods.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethodsLookup;

public class ListPaymentMethodsLookupQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListPaymentMethodsLookupQuery, IEnumerable<LookupItem>>
{
	public async Task<IEnumerable<LookupItem>> Handle(ListPaymentMethodsLookupQuery query, CancellationToken ct)
	{
		return await context.PaymentMethods.GetActiveLookupListAsync(ct);
	}
}
