using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Billings.ListRecentBills;

[AuthorizeCommand(Permissions = Permissions.Billing.List)]
public record ListRecentBillsQuery(int CustomerId, string? Email) : IRequest<List<CustomerBillsResponse>>;
