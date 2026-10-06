using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Customers.Common;


namespace PharmaPOS.Application.Features.Customers.SearchCustomers;

[AuthorizeCommand(Permissions = Permissions.Customer.List)]
public record SearchCustomersQuery(string Term) : IRequest<List<CustomerSearchResult>>;



