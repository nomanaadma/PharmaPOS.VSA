using ErrorOr;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Features.Suppliers.Common;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Domain.SupplierAggregate;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Suppliers.CreateSupplier;

public class CreateSupplierCommandHandler(
	ApplicationDbContext context,
	ILogger<CreateSupplierCommandHandler> logger) : IRequestHandler<CreateSupplierCommand, ErrorOr<Created>>
{
	public async Task<ErrorOr<Created>> Handle(CreateSupplierCommand command, CancellationToken ct)
	{
		var request = command.Request;

		if (await context.Suppliers.ExistsByEmailAsync(request.Email, null, ct))
			return SupplierApplicationErrors.EmailNotUnique;

		var supplierFields = request.Adapt<SupplierFields>();

		var supplierResult = Supplier.Create(supplierFields);
		if (supplierResult.IsError)
			return supplierResult.Errors;

		var supplier = supplierResult.Value;
		await context.Suppliers.AddAsync(supplier, ct);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Supplier {SupplierId} '{Name}' created", supplier.Id, supplier.Name);
		return Result.Created;
	}
}


