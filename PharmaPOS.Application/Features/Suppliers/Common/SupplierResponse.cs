namespace PharmaPOS.Application.Features.Suppliers.Common;

public record SupplierResponse(int Id,
	string Name,
	string Email,
	string Phone,
	string? Address
);


