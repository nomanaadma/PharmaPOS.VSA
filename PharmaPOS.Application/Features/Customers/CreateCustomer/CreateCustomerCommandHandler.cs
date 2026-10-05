using ErrorOr;
using MediatR;
using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Application.Services;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Customers.CreateCustomer;

public class CreateCustomerCommandHandler(
	ApplicationDbContext context,
	CustomerService customerService) : IRequestHandler<CreateCustomerCommand, ErrorOr<Created>>
{
	public async Task<ErrorOr<Created>> Handle(CreateCustomerCommand command, CancellationToken ct)
	{
		var request = command.Request;

		if (request.Email != null && await context.Customers.ExistsByEmailAsync(request.Email, null, ct))
			return CustomerApplicationErrors.EmailNotUnique;

		
		var customerResult = await customerService.SaveCustomerAsync(request, "Customer {CustomerId} created", ct);
		if(customerResult.IsError)
			return customerResult.Errors;
		
		return Result.Created;

	}
}


