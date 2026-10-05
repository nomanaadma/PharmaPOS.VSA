using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.MedicineAggregate;

using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Medicines.CreateMedicine;

public class CreateMedicineCommandHandler(
	ApplicationDbContext context,
	ILogger<CreateMedicineCommandHandler> logger) : IRequestHandler<CreateMedicineCommand, ErrorOr<Created>>
{
	public async Task<ErrorOr<Created>> Handle(CreateMedicineCommand command, CancellationToken ct)
	{
		var medicineFields = command.Request.Adapt<MedicineFields>();

		var medicineResult = Medicine.Create(medicineFields);
		if (medicineResult.IsError)
			return medicineResult.Errors;

		var medicine = medicineResult.Value;
		await context.Medicines.AddAsync(medicine, ct);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Medicine {MedicineId} '{Name}' created", medicine.Id, medicine.Name);
		return Result.Created;
	}
}

