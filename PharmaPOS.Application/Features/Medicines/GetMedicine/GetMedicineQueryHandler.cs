using ErrorOr;
using Mapster;
using MediatR;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Contracts.Responses;
using PharmaPOS.Domain.CategoryAggregate;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.MedicineAggregate;
using PharmaPOS.Application.Features.Categories.Common;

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
		
		var categoryName = await context.Categories.GetNameByIdAsync(medicine.CategoryId, ct);
			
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

