using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.PaymentMethods.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.PaymentMethodAggregate;

namespace PharmaPOS.Application.Features.PaymentMethods.UpdatePaymentMethod;

public class UpdatePaymentMethodCommandHandler(
	ApplicationDbContext context,
	ILogger<UpdatePaymentMethodCommandHandler> logger) : IRequestHandler<UpdatePaymentMethodCommand, ErrorOr<Updated>>
{
	public async Task<ErrorOr<Updated>> Handle(UpdatePaymentMethodCommand command, CancellationToken ct)
	{
		var request = command.Request;

		var method = await context.PaymentMethods.FindAsync([command.Id], ct);
		if (method == null)
			return CommonErrors<PaymentMethod>.NotFound(command.Id);

		if (await context.PaymentMethods.ExistsByNameAsync(request.Name, command.Id, ct))
			return PaymentMethodApplicationErrors.NameNotUnique;

		var paymentMethodFields = request.Adapt<PaymentMethodFields>();

		var updateResult = method.Update(paymentMethodFields);
		if (updateResult.IsError)
			return updateResult.Errors;

		context.PaymentMethods.Update(method);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Payment method {MethodId} updated", command.Id);
		return Result.Updated;
	}
}
