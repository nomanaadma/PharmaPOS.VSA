using Mapster;
using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Customers.ListCustomers;

public class ListCustomersQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListCustomersQuery, List<CustomerResponse>>
{
	public async Task<List<CustomerResponse>> Handle(ListCustomersQuery query, CancellationToken ct)
	{
		var customers = await context.Customers.OrderByDescending(c => c.CreatedDate).ToListAsync(ct);
		var customerResponse = customers.Adapt<List<CustomerResponse>>();
		return customerResponse;
	}
}

