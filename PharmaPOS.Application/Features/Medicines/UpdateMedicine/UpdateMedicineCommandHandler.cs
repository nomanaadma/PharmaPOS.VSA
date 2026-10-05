using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.MedicineAggregate;

using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Persistence;
using Microsoft.EntityFrameworkCore;
namespace PharmaPOS.Application.Features.Medicines.UpdateMedicine;

public class UpdateMedicineCommandHandler(
	ApplicationDbContext context,
	ILogger<UpdateMedicineCommandHandler> logger) : IRequestHandler<UpdateMedicineCommand, ErrorOr<Updated>>
{
	public async Task<ErrorOr<Updated>> Handle(UpdateMedicineCommand command, CancellationToken ct)
	{
		var medicine = await context.Medicines.FindAsync([command.Id], ct);

		if (medicine == null)
			return CommonErrors<Medicine>.NotFound(command.Id);

		var medicineFields = command.Request.Adapt<MedicineFields>();

		var updateResult = medicine.Update(medicineFields);
		if (updateResult.IsError)
			return updateResult.Errors;

		context.Medicines.Update(medicine);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Medicine {MedicineId} '{Name}' updated", medicine.Id, medicine.Name);
		return Result.Updated;
	}
}


