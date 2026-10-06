using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Suppliers.Common;


namespace PharmaPOS.Application.Features.Suppliers.UpdateSupplier;

[AuthorizeCommand(Permissions = Permissions.Suppliers.Edit)]
public record UpdateSupplierCommand(int Id, SupplierRequest Request) : IRequest<ErrorOr<Updated>>;




