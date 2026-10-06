using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Medicines.Common;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.MedicineAggregate;

using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Medicines.DeleteMedicine;

public class DeleteMedicineCommandHandler(
	ApplicationDbContext context,
	ILogger<DeleteMedicineCommandHandler> logger) : IRequestHandler<DeleteMedicineCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeleteMedicineCommand command, CancellationToken ct)
	{
		var medicine = await context.Medicines.FindAsync([command.Id], ct);

		if (medicine == null)
			return CommonErrors<Medicine>.NotFound(command.Id);

		var hasBatches = await context.Batches.AnyAsync(b => b.MedicineId == command.Id, ct);
		if (hasBatches)
			return MedicineApplicationErrors.CannotDeleteWithBatches;

		context.Medicines.Remove(medicine);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Medicine {MedicineId} deleted", command.Id);
		return Result.Deleted;
	}
}





