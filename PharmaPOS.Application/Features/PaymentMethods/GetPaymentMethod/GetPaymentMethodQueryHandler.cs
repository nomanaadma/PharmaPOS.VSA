using ErrorOr;
using Mapster;
using MediatR;
using PharmaPOS.Application.Persistence;

using PharmaPOS.Application.Features.PaymentMethods.Common;

using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.PaymentMethodAggregate;

namespace PharmaPOS.Application.Features.PaymentMethods.GetPaymentMethod;

public class GetPaymentMethodQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetPaymentMethodQuery, ErrorOr<PaymentMethodResponse>>
{
	public async Task<ErrorOr<PaymentMethodResponse>> Handle(GetPaymentMethodQuery query, CancellationToken ct)
	{
		var method = await context.PaymentMethods.FindAsync([query.Id], ct);
		if (method == null)
			return CommonErrors<PaymentMethod>.NotFound(query.Id);

		var methodResponse = method.Adapt<PaymentMethodResponse>();
		return methodResponse;
	}
}




