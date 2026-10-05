using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.PaymentMethodAggregate;

namespace PharmaPOS.Application.Features.PaymentMethods.DeletePaymentMethod;

public class DeletePaymentMethodCommandHandler(
	ApplicationDbContext context,
	ILogger<DeletePaymentMethodCommandHandler> logger) : IRequestHandler<DeletePaymentMethodCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeletePaymentMethodCommand command, CancellationToken ct)
	{
		var method = await context.PaymentMethods.FindAsync([command.Id], ct);
		if (method == null)
			return CommonErrors<PaymentMethod>.NotFound(command.Id);

		context.PaymentMethods.Remove(method);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Payment method {MethodId} deleted", command.Id);
		return Result.Deleted;
	}
}
