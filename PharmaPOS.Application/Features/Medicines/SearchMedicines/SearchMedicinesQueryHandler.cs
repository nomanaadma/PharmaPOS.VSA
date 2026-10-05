using MediatR;
using PharmaPOS.Application.Interfaces;

using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Medicines.SearchMedicines;

public class SearchMedicinesQueryHandler(
	ApplicationDbContext context) : IRequestHandler<SearchMedicinesQuery, object>
{
	public async Task<object> Handle(SearchMedicinesQuery query, CancellationToken ct)
	{
		return await context.Medicines.SearchMedicinesAsync(query.Term, 10, ct);
	}
}

