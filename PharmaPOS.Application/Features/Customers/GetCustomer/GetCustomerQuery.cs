using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Customers.Common;


namespace PharmaPOS.Application.Features.Customers.GetCustomer;

[AuthorizeCommand(Permissions = Permissions.Customer.View)]
public record GetCustomerQuery(int Id) : IRequest<ErrorOr<CustomerResponse>>;



