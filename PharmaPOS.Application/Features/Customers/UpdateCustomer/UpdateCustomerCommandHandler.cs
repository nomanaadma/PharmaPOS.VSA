using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.CustomerAggregate;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Customers.UpdateCustomer;

public class UpdateCustomerCommandHandler(
	ApplicationDbContext context,
	ILogger<UpdateCustomerCommandHandler> logger) : IRequestHandler<UpdateCustomerCommand, ErrorOr<Updated>>
{
	public async Task<ErrorOr<Updated>> Handle(UpdateCustomerCommand command, CancellationToken ct)
	{
		var request = command.Request;

		var customer = await context.Customers.FindAsync([command.Id], ct);
		if (customer == null)
			return CommonErrors<Customer>.NotFound(command.Id);

		if (request.Email != null && await context.Customers.ExistsByEmailAsync(request.Email, command.Id, ct))
			return CustomerApplicationErrors.EmailNotUnique;
		
		var customerFields = request.Adapt<CustomerFields>();
		
		var updateResult = customer.Update(customerFields);
		if (updateResult.IsError)
			return updateResult.Errors;

		context.Customers.Update(customer);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Customer {CustomerId} updated", command.Id);
		return Result.Updated;
	}
}



