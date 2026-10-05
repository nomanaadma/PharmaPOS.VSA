using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.CustomerAggregate;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Billings.Common;

namespace PharmaPOS.Application.Features.Customers.DeleteCustomer;

public class DeleteCustomerCommandHandler(
	ApplicationDbContext context,
	ILogger<DeleteCustomerCommandHandler> logger) : IRequestHandler<DeleteCustomerCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeleteCustomerCommand command, CancellationToken ct)
	{
		var customer = await context.Customers.FindAsync([command.Id], ct);
		if (customer == null)
			return CommonErrors<Customer>.NotFound(command.Id);

		var hasBills = await context.Bills.HasBillsByCustomerAsync(command.Id, ct);
		if (hasBills)
			return CustomerApplicationErrors.CannotDeleteWithBills;

		context.Customers.Remove(customer);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Customer {CustomerId} deleted", command.Id);
		return Result.Deleted;
	}
}




