using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Persistence;


using PharmaPOS.Domain.CategoryAggregate;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.MedicineAggregate;

namespace PharmaPOS.Application.Features.Medicines.GetMedicine;

public class GetMedicineQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetMedicineQuery, ErrorOr<MedicineResponse>>
{
	public async Task<ErrorOr<MedicineResponse>> Handle(GetMedicineQuery query, CancellationToken ct)
	{
		var medicine = await context.Medicines.FindAsync([query.Id], ct);
		if (medicine == null)
		{
			return CommonErrors<Medicine>.NotFound(query.Id);
		}
		
		var categoryName = await context.Categories
			.Where(c => c.Id == medicine.CategoryId)
			.Select(c => c.Name)
			.FirstOrDefaultAsync(ct);
			
		if (categoryName == null)
		{
			return  CommonErrors<Category>.NotFound(medicine.CategoryId);
		}
		
		var response = medicine.Adapt<MedicineResponse>() with
		{
			CategoryName = categoryName
		};

		return response;
	}
}





