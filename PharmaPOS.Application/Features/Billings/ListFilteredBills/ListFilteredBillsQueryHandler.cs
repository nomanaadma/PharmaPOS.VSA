using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Extensions;

namespace PharmaPOS.Application.Features.Billings.ListFilteredBills;

public class ListFilteredBillsQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListFilteredBillsQuery, DataTableResponse<BillingListResponse>>
{
	public async Task<DataTableResponse<BillingListResponse>> Handle(ListFilteredBillsQuery query, CancellationToken ct)
	{
		var mappedQuery = context.Bills.Select(b => new BillingListResponse {
			Id = b.Id,
			Date = b.Date,
			SubTotal = b.SubTotal,
			Tax = b.Tax,
			Discount = b.Discount,
			Amount = b.Amount,
			Note = b.Note,
			Name = b.Name
		}).AsQueryable();
		
		return await mappedQuery.ToDataTableAsync(query.Request, query.Columns, ct);
	}
}

