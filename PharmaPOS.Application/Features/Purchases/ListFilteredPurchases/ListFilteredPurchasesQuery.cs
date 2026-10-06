using MediatR;
using PharmaPOS.Application.Common.Dtos;
using PharmaPOS.Application.Features.Purchases.Common;
using PharmaPOS.Application.Helpers;




namespace PharmaPOS.Application.Features.Purchases.ListFilteredPurchases;

public record ListFilteredPurchasesQuery(
	DataTableRequest Request, 
	DataTableColumnMap<PurchaseListResponse> Columns) : IRequest<DataTableResponse<PurchaseListResponse>>;




