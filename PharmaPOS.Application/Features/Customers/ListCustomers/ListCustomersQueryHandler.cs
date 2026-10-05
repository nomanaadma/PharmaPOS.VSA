using Mapster;
using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Customers.ListCustomers;

public class ListCustomersQueryHandler(
	ICustomerRepository customerRepo) : IRequestHandler<ListCustomersQuery, List<CustomerResponse>>
{
	public async Task<List<CustomerResponse>> Handle(ListCustomersQuery query, CancellationToken ct)
	{
		var customers = await customerRepo.GetAllAsync(ct);
		var customerResponse = customers.Adapt<List<CustomerResponse>>();
		return customerResponse;
	}
}
