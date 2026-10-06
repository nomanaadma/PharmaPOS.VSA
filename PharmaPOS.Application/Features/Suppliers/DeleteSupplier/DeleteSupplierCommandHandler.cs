using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Suppliers.Common;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.SupplierAggregate;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Purchases.Common;

namespace PharmaPOS.Application.Features.Suppliers.DeleteSupplier;

public class DeleteSupplierCommandHandler(
	ApplicationDbContext context,
	ILogger<DeleteSupplierCommandHandler> logger) : IRequestHandler<DeleteSupplierCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeleteSupplierCommand command, CancellationToken ct)
	{
		var supplier = await context.Suppliers.FindAsync([command.Id], ct);
		if (supplier == null)
			return CommonErrors<Supplier>.NotFound(command.Id);

		var hasPurchases = await context.Purchases.AnyAsync(p => p.SupplierId == command.Id, ct);
		if (hasPurchases)
			return SupplierApplicationErrors.CannotDeleteWithPurchases;

		context.Suppliers.Remove(supplier);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Supplier {SupplierId} deleted", command.Id);
		return Result.Deleted;
	}
}





