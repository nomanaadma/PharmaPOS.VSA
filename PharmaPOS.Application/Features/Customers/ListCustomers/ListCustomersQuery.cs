using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Customers.ListCustomers;

[AuthorizeCommand(Permissions = Permissions.Customer.List)]
public record ListCustomersQuery : IRequest<List<CustomerResponse>>;
