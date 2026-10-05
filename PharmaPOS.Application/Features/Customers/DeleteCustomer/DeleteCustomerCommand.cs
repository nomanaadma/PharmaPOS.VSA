using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Customers.DeleteCustomer;

[AuthorizeCommand(Permissions = Permissions.Customer.Delete)]
public record DeleteCustomerCommand(int Id) : IRequest<ErrorOr<Deleted>>;
