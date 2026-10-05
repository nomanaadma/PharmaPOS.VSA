using MediatR;
using PharmaPOS.Application.Features.Reports.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Reports.GetIncomeExpenseReport;

public class GetIncomeExpenseReportQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetIncomeExpenseReportQuery, StatsReportResponse>
{
	public async Task<StatsReportResponse> Handle(GetIncomeExpenseReportQuery query, CancellationToken ct)
	{
		return await context.GetIncomeExpenseReportAsync(query.Request, ct);
	}
}
