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
		return await context.Customers
			.Where(c => EF.Functions.ILike(c.FirstName, $"%{query.Term}%") ||
			            EF.Functions.ILike(c.LastName, $"%{query.Term}%") ||
			            (c.Mobile != null && EF.Functions.ILike(c.Mobile, $"%{query.Term}%")))
			.Take(7)
			.Select(c => new CustomerSearchResult(
				c.Id,
				c.FirstName + " " + c.LastName,
				c.Email,
				c.Mobile
			))
			.ToListAsync(ct);
	}
}

