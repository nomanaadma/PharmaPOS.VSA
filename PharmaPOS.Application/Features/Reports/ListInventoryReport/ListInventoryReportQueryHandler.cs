using MediatR;
using PharmaPOS.Application.Features.Reports.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Reports.ListInventoryReport;

public class ListInventoryReportQueryHandler(
	ApplicationDbContext context) : IRequestHandler<ListInventoryReportQuery, List<InventoryReportResponse>>
{
	public async Task<List<InventoryReportResponse>> Handle(ListInventoryReportQuery query, CancellationToken ct)
	{
		return await context.GetInventoryReportAsync(ct);
	}
}
