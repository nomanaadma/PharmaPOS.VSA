using ErrorOr;
using MediatR;
using Mapster;
using PharmaPOS.Domain.CustomerAggregate;
using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Application.Interfaces;


using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Customers.CreateCustomer;

public class CreateCustomerCommandHandler(
	ApplicationDbContext context) : IRequestHandler<CreateCustomerCommand, ErrorOr<Created>>
{
	public async Task<ErrorOr<Created>> Handle(CreateCustomerCommand command, CancellationToken ct)
	{
		var request = command.Request;

		if (request.Email != null && await context.Customers.ExistsByEmailAsync(request.Email, null, ct))
			return CustomerApplicationErrors.EmailNotUnique;

		var details = request.Adapt<CustomerFields>();
		
		var customerResult = Customer.Create(details);
		if (customerResult.IsError)
			return customerResult.Errors;

		var customer = customerResult.Value;
		await context.Customers.AddAsync(customer, ct);
		await context.SaveChangesAsync(ct);
		
		return Result.Created;

	}
}



