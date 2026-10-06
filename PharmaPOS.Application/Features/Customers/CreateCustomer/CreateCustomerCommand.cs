using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Customers.Common;


namespace PharmaPOS.Application.Features.Customers.CreateCustomer;

[AuthorizeCommand(Permissions = Permissions.Customer.Add)]
public record CreateCustomerCommand(CustomerRequest Request) : IRequest<ErrorOr<Created>>;



