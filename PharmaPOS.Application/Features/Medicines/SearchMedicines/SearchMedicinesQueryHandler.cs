using MediatR;
using PharmaPOS.Contracts.Responses;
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
		return await context.Medicines
			.Where(m => EF.Functions.ILike(m.Name, $"%{query.Term}%"))
			.Take(10)
			.Select(m => new MedicineSearchResult
			(
				m.Id,
				m.Name,
				m.Generic
			))
			.ToListAsync(ct);
	}
}


