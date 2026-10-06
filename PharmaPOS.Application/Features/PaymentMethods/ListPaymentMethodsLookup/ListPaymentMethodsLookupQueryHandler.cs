using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.PaymentMethods.Common;
using PharmaPOS.Application.Persistence;

using PharmaPOS.Application.Common.Models;


namespace PharmaPOS.Application.Features.PaymentMethods.ListPaymentMethodsLookup;

public class ListPaymentMethodsLookupQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListPaymentMethodsLookupQuery, IEnumerable<LookupItem>>
{
	public async Task<IEnumerable<LookupItem>> Handle(ListPaymentMethodsLookupQuery query, CancellationToken ct)
	{
		return await context.PaymentMethods
			.Where(pm => pm.Status == PharmaPOS.Shared.Enums.Status.Active)
			.Select(pm => new LookupItem(pm.Id.ToString(), pm.Name))
			.ToListAsync(ct);
	}
}





