using ErrorOr;
using Mapster;
using MediatR;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.CustomerAggregate;
using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Customers.GetCustomer;

public class GetCustomerQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetCustomerQuery, ErrorOr<CustomerResponse>>
{
	public async Task<ErrorOr<CustomerResponse>> Handle(GetCustomerQuery query, CancellationToken ct)
	{
		var customer = await context.Customers.FindAsync([query.Id], ct);
		if (customer == null)
			return CommonErrors<Customer>.NotFound(query.Id);
				
		var customerResponse =  customer.Adapt<CustomerResponse>();				

		return customerResponse;
	}
}




