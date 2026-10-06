using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Purchases.Common;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.PurchaseAggregate;

using PharmaPOS.Application.Features.Batches.Common;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Purchases.DeletePurchase;

public class DeletePurchaseCommandHandler(
	ApplicationDbContext context,
	ILogger<DeletePurchaseCommandHandler> logger) : IRequestHandler<DeletePurchaseCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeletePurchaseCommand command, CancellationToken ct)
	{
		var purchase = await context.Purchases.FindAsync([command.Id], ct);

		if (purchase == null)
			return CommonErrors<Purchase>.NotFound(command.Id);
		
		var hasSoldBatches = await context.Batches
			.AnyAsync(b => b.PurchaseId == command.Id && b.Sold > 0, ct);

		if (hasSoldBatches)
			return PurchaseApplicationErrors.CannotDeleteSoldPurchase;
		
		await context.Batches
			.Where(b => b.PurchaseId == command.Id)
			.ExecuteDeleteAsync(ct);
		
		context.Purchases.Remove(purchase);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Purchase {PurchaseId} deleted", command.Id);
		return Result.Deleted;
	}
}




