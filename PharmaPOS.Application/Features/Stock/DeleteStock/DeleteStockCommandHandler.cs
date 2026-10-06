using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Stock.Common;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.Common.Enums;

namespace PharmaPOS.Application.Features.Stock.DeleteStock;

public class DeleteStockCommandHandler(
	ApplicationDbContext context,
	ILogger<DeleteStockCommandHandler> logger) : IRequestHandler<DeleteStockCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeleteStockCommand command, CancellationToken ct)
	{
		var batch = await context.Batches.FindAsync([command.Id], ct);

		if (batch == null)
			return StockApplicationErrors.NotFound;
		
		batch.UpdateStatus(Status.InActive);
		await context.SaveChangesAsync(ct);
		
		logger.LogInformation("Stock {BatchId} marked as InActive", command.Id);
		return Result.Deleted;
	}
}


