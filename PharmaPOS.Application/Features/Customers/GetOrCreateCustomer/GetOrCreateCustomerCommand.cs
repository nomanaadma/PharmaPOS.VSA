using ErrorOr;
using MediatR;
using PharmaPOS.Application.Features.Customers.Common;


namespace PharmaPOS.Application.Features.Customers.GetOrCreateCustomer;

public record GetOrCreateCustomerCommand(CustomerRequest Request) : IRequest<ErrorOr<int>>;



