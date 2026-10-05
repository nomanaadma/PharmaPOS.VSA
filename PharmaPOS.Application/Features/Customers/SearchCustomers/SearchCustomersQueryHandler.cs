using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Customers.SearchCustomers;

public class SearchCustomersQueryHandler(
	ApplicationDbContext context) : IRequestHandler<SearchCustomersQuery, List<CustomerSearchResult>>
{
	public async Task<List<CustomerSearchResult>> Handle(SearchCustomersQuery query, CancellationToken ct)
	{
		return await context.Customers.SearchCustomersAsync(query.Term, 7, ct);
	}
}

