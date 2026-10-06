using MediatR;

using PharmaPOS.Application.Common.Models;


namespace PharmaPOS.Application.Features.Categories.ListCategoriesLookup;

public record ListCategoriesLookupQuery : IRequest<IEnumerable<LookupItem>>;




