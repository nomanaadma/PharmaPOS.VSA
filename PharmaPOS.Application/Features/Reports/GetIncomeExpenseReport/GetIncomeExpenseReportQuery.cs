using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Requests;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Reports.GetIncomeExpenseReport;

[AuthorizeCommand(Permissions = Permissions.Reports.View)]
public record GetIncomeExpenseReportQuery(InventoryReportRequest Request) : IRequest<StatsReportResponse>;
