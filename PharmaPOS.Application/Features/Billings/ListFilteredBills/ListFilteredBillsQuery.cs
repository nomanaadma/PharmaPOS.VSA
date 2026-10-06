using MediatR;
using PharmaPOS.Application.Common.Dtos;
using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Helpers;




namespace PharmaPOS.Application.Features.Billings.ListFilteredBills;

public record ListFilteredBillsQuery(
	DataTableRequest Request, 
	DataTableColumnMap<BillingListResponse> Columns) : IRequest<DataTableResponse<BillingListResponse>>;




