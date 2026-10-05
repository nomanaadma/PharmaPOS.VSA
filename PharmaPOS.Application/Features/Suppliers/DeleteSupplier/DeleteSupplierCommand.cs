using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Suppliers.DeleteSupplier;

[AuthorizeCommand(Permissions = Permissions.Suppliers.Delete)]
public record DeleteSupplierCommand(int Id) : IRequest<ErrorOr<Deleted>>;
