using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Customers.Common;


namespace PharmaPOS.Application.Features.Customers.UpdateCustomer;

[AuthorizeCommand(Permissions = Permissions.Customer.Edit)]
public record UpdateCustomerCommand(int Id, CustomerRequest Request) : IRequest<ErrorOr<Updated>>;



