using ErrorOr;
using MediatR;
using PharmaPOS.Contracts.Requests;

namespace PharmaPOS.Application.Features.Customers.GetOrCreateCustomer;

public record GetOrCreateCustomerCommand(CustomerRequest Request) : IRequest<ErrorOr<int>>;
