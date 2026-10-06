using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Persistence;

using PharmaPOS.Application.Features.PaymentMethods.Common;


namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethods;

public class ListPaymentMethodsQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListPaymentMethodsQuery, List<PaymentMethodResponse>>
{
	public async Task<List<PaymentMethodResponse>> Handle(ListPaymentMethodsQuery query, CancellationToken ct)
	{
		var methods = await context.PaymentMethods.ToListAsync(ct);
		var methodsResponse = methods.Adapt<List<PaymentMethodResponse>>();
		return methodsResponse;
	}
}




