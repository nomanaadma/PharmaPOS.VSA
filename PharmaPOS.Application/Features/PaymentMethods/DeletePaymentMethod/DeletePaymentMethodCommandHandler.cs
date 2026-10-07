using ErrorOr;
using MediatR;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.PaymentMethodAggregate;

namespace PharmaPOS.Application.Features.PaymentMethods.DeletePaymentMethod;

public class DeletePaymentMethodCommandHandler(
	ApplicationDbContext context) : IRequestHandler<DeletePaymentMethodCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeletePaymentMethodCommand command, CancellationToken ct)
	{
		var method = await context.PaymentMethods.FindAsync([command.Id], ct);
		if (method == null)
			return CommonErrors<PaymentMethod>.NotFound(command.Id);

		context.PaymentMethods.Remove(method);
		await context.SaveChangesAsync(ct);
		return Result.Deleted;
	}
}

