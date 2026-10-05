using MediatR;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Categories.ListCategoriesLookup;

public record ListCategoriesLookupQuery : IRequest<IEnumerable<LookupItem>>;
