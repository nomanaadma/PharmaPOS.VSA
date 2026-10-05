using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Reports.ListInventoryReport;

[AuthorizeCommand(Permissions = Permissions.Reports.View)]
public record ListInventoryReportQuery : IRequest<List<InventoryReportResponse>>;
