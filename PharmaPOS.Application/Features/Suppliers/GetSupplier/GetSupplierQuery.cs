using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Suppliers.GetSupplier;

[AuthorizeCommand(Permissions = Permissions.Suppliers.Edit)]
public record GetSupplierQuery(int Id) : IRequest<ErrorOr<SupplierResponse>>;
