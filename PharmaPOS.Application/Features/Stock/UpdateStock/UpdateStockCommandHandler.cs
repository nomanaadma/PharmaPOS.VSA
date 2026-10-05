using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Stock.Common;
using PharmaPOS.Application.Interfaces;

using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Stock.UpdateStock;

public class UpdateStockCommandHandler(
	ApplicationDbContext context,
	ILogger<UpdateStockCommandHandler> logger) : IRequestHandler<UpdateStockCommand, ErrorOr<Updated>>
{
	public async Task<ErrorOr<Updated>> Handle(UpdateStockCommand command, CancellationToken ct)
	{
		var batch = await context.Batches.GetBatchAsync(command.MedicineId, command.Id, ct);
		
		if (batch == null)
			return StockApplicationErrors.NotFound;
		
		var targetTotalSold = batch.Pricing.Qty - command.Available;
		var quantityJustSold = targetTotalSold - batch.Sold;

		var soldResult = batch.UpdateSold(quantityJustSold);
		if (soldResult.IsError)
			return soldResult.Errors;
		
		await context.SaveChangesAsync(ct);
		
		logger.LogInformation("Stock {BatchId} for Medicine {MedicineId} updated to available: {Available}", command.Id, command.MedicineId, command.Available);
		return Result.Updated;
	}
}


