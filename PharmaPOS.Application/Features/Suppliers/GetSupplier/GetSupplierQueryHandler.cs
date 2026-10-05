using ErrorOr;
using Mapster;
using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.SupplierAggregate;

using PharmaPOS.Application.Features.Suppliers.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Suppliers.GetSupplier;

public class GetSupplierQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetSupplierQuery, ErrorOr<SupplierResponse>>
{
	public async Task<ErrorOr<SupplierResponse>> Handle(GetSupplierQuery query, CancellationToken ct)
	{
		var supplier = await context.Suppliers.FindAsync([query.Id], ct);
		if (supplier == null)
			return CommonErrors<Supplier>.NotFound(query.Id);

		var supplierResponse = supplier.Adapt<SupplierResponse>();
		return supplierResponse;
	}
}


