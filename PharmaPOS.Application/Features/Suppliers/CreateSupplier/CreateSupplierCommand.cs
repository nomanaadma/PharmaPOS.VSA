using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Suppliers.Common;


namespace PharmaPOS.Application.Features.Suppliers.CreateSupplier;

[AuthorizeCommand(Permissions = Permissions.Suppliers.Add)]
public record CreateSupplierCommand(SupplierRequest Request) : IRequest<ErrorOr<Created>>;




