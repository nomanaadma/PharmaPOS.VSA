using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Billings.ListFilteredBills;

public class ListFilteredBillsQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListFilteredBillsQuery, DataTableResponse<BillingListResponse>>
{
	public async Task<DataTableResponse<BillingListResponse>> Handle(ListFilteredBillsQuery query, CancellationToken ct)
	{
		return await context.Bills.GetFilteredBillsAsync(query.Request, query.Columns, ct);
	}
}

