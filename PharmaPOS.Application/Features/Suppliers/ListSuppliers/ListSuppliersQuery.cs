using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Suppliers.ListSuppliers;

[AuthorizeCommand(Permissions = Permissions.Suppliers.List)]
public record ListSuppliersQuery : IRequest<List<SupplierResponse>>;
