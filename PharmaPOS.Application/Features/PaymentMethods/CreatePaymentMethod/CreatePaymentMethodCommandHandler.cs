using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.PaymentMethods.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.PaymentMethodAggregate;

namespace PharmaPOS.Application.Features.PaymentMethods.CreatePaymentMethod;

public class CreatePaymentMethodCommandHandler(
	ApplicationDbContext context,
	ILogger<CreatePaymentMethodCommandHandler> logger) : IRequestHandler<CreatePaymentMethodCommand, ErrorOr<Created>>
{
	public async Task<ErrorOr<Created>> Handle(CreatePaymentMethodCommand command, CancellationToken ct)
	{
		var request = command.Request;

		if (await context.PaymentMethods.ExistsByNameAsync(request.Name, null, ct))
			return PaymentMethodApplicationErrors.NameNotUnique;

		var paymentMethodFields = request.Adapt<PaymentMethodFields>();

		var methodResult = PaymentMethod.Create(paymentMethodFields);
		if (methodResult.IsError)
			return methodResult.Errors;

		var method = methodResult.Value;
		context.PaymentMethods.Add(method);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Payment method {MethodId} '{Name}' created", method.Id, method.Name);
		return Result.Created;
	}
}
