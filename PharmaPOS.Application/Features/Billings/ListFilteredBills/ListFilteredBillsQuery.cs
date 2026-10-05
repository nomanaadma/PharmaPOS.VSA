using MediatR;
using PharmaPOS.Application.Helpers;
using PharmaPOS.Contracts.Requests;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Billings.ListFilteredBills;

public record ListFilteredBillsQuery(
	DataTableRequest Request, 
	DataTableColumnMap<BillingListResponse> Columns) : IRequest<DataTableResponse<BillingListResponse>>;
