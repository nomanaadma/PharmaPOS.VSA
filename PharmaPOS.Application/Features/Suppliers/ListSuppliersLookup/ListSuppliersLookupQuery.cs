using MediatR;

using PharmaPOS.Application.Common.Models;


namespace PharmaPOS.Application.Features.Suppliers.ListSuppliersLookup;

public record ListSuppliersLookupQuery : IRequest<IEnumerable<LookupItem>>;




