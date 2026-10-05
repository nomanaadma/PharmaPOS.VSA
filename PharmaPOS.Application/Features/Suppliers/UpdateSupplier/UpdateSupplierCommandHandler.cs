using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Suppliers.Common;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.Common.Errors;
using PharmaPOS.Domain.SupplierAggregate;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Suppliers.UpdateSupplier;

public class UpdateSupplierCommandHandler(
	ApplicationDbContext context,
	ILogger<UpdateSupplierCommandHandler> logger) : IRequestHandler<UpdateSupplierCommand, ErrorOr<Updated>>
{
	public async Task<ErrorOr<Updated>> Handle(UpdateSupplierCommand command, CancellationToken ct)
	{
		var request = command.Request;

		var supplier = await context.Suppliers.FindAsync([command.Id], ct);
		if (supplier == null)
			return CommonErrors<Supplier>.NotFound(command.Id);

		if (await context.Suppliers.ExistsByEmailAsync(request.Email, command.Id, ct))
			return SupplierApplicationErrors.EmailNotUnique;

		var supplierFields = request.Adapt<SupplierFields>();

		var updateResult = supplier.Update(supplierFields);
		if (updateResult.IsError)
			return updateResult.Errors;

		context.Suppliers.Update(supplier);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Supplier {SupplierId} updated", command.Id);
		return Result.Updated;
	}
}



