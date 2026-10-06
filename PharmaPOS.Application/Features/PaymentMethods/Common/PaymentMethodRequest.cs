using PharmaPOS.Shared.Enums;

namespace PharmaPOS.Application.Features.PaymentMethods.Common;

public record PaymentMethodRequest(
	int Id,
	string Name,
	Status Status
);

