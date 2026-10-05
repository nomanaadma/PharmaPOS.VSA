using MediatR;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Suppliers.ListSuppliersLookup;

public record ListSuppliersLookupQuery : IRequest<IEnumerable<LookupItem>>;
