using Mapster;
using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Application.Features.Customers.Common;


using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Billings.ListRecentBills;

public class ListRecentBillsQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListRecentBillsQuery, List<CustomerBillsResponse>>
{
	public async Task<List<CustomerBillsResponse>> Handle(ListRecentBillsQuery query, CancellationToken ct)
	{
		var bills = await context.Bills
			.Where(b => b.CustomerId == query.CustomerId || (query.Email != null && b.Email == query.Email))
			.OrderByDescending(b => b.Date)
			.Take(20)
			.ToListAsync(ct);
		var billsResponse = bills.Adapt<List<CustomerBillsResponse>>();
		return billsResponse;
	}
}



