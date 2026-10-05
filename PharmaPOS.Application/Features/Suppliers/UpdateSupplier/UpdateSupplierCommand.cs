using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Requests;

namespace PharmaPOS.Application.Features.Suppliers.UpdateSupplier;

[AuthorizeCommand(Permissions = Permissions.Suppliers.Edit)]
public record UpdateSupplierCommand(int Id, SupplierRequest Request) : IRequest<ErrorOr<Updated>>;
