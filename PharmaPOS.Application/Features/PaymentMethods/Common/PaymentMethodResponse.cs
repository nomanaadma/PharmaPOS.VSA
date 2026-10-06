using PharmaPOS.Shared.Enums;

namespace PharmaPOS.Application.Features.PaymentMethods.Common;

public record PaymentMethodResponse(int Id,
	string Name,
	Status Status
);

