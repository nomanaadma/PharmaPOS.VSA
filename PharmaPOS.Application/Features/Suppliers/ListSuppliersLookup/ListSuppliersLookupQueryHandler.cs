using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Suppliers.ListSuppliersLookup;

public class ListSuppliersLookupQueryHandler(
	ISupplierRepository supplierRepo) : IRequestHandler<ListSuppliersLookupQuery, IEnumerable<LookupItem>>
{
	public async Task<IEnumerable<LookupItem>> Handle(ListSuppliersLookupQuery query, CancellationToken ct)
	{
		return await supplierRepo.GetLookupListAsync(ct);
	}
}
