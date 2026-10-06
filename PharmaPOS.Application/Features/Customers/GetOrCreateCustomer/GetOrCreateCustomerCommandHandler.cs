using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Requests;
using PharmaPOS.Domain.CustomerAggregate;

namespace PharmaPOS.Application.Features.Customers.GetOrCreateCustomer;

public class GetOrCreateCustomerCommandHandler(ApplicationDbContext context) : IRequestHandler<GetOrCreateCustomerCommand, ErrorOr<int>>
{
	public async Task<ErrorOr<int>> Handle(GetOrCreateCustomerCommand command, CancellationToken ct)
	{
		var request = command.Request;

		if (request.Id > 0)
			return request.Id.Value;
			
		Customer? existingCustomer = null;
		if (!string.IsNullOrWhiteSpace(request.Email) || !string.IsNullOrWhiteSpace(request.Mobile))
		{
			existingCustomer = await context.Customers
				.FirstOrDefaultAsync(c => 
					(!string.IsNullOrWhiteSpace(request.Email) && c.Email == request.Email) || 
					(!string.IsNullOrWhiteSpace(request.Mobile) && c.Mobile == request.Mobile), ct);
		}
		
		if (existingCustomer != null)
			return existingCustomer.Id;
		
		var details = request.Adapt<CustomerFields>();
		
		var customerResult = Customer.Create(details);
		if (customerResult.IsError)
			return customerResult.Errors;

		var customer = customerResult.Value;
		await context.Customers.AddAsync(customer, ct);
		await context.SaveChangesAsync(ct);

		return customer.Id;
	}
}
