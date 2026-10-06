namespace PharmaPOS.Application.Features.Suppliers.Common;

public record SupplierRequest(
	int Id,
	string Name,
	string Email,
	string Phone,
	string? Address
);

