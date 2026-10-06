using PharmaPOS.Domain.Common.Enums;
using PharmaPOS.Domain.CustomerAggregate;

namespace PharmaPOS.Application.Features.Customers.Common;

public record CustomerRequest(
	int? Id,
	string FirstName,
	string LastName,
	string? Email,
	string? Mobile,
	Gender Gender,
	Status Status
);


