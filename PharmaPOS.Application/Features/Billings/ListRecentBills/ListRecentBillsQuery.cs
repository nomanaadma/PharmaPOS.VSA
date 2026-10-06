using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Customers.Common;


namespace PharmaPOS.Application.Features.Billings.ListRecentBills;

[AuthorizeCommand(Permissions = Permissions.Billing.List)]
public record ListRecentBillsQuery(int CustomerId, string? Email) : IRequest<List<CustomerBillsResponse>>;



