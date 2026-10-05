using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethodsLookup;

public class ListPaymentMethodsLookupQueryHandler(
	IPaymentMethodRepository paymentMethodRepo) : IRequestHandler<ListPaymentMethodsLookupQuery, IEnumerable<LookupItem>>
{
	public async Task<IEnumerable<LookupItem>> Handle(ListPaymentMethodsLookupQuery query, CancellationToken ct)
	{
		return await paymentMethodRepo.GetActiveLookupListAsync(ct);
	}
}
