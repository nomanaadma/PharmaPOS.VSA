using MediatR;
using PharmaPOS.Application.Authorization;

using PharmaPOS.Application.Features.Reports.Common;



namespace PharmaPOS.Application.Features.Reports.GetIncomeExpenseReport;

[AuthorizeCommand(Permissions = Permissions.Reports.View)]
public record GetIncomeExpenseReportQuery(InventoryReportRequest Request) : IRequest<StatsReportResponse>;




