using ErrorOr;

namespace PharmaPOS.Application.Features.PaymentMethods.Common;

public static class PaymentMethodApplicationErrors
{
	public static readonly Error NameNotUnique =
		Error.Conflict("PaymentMethod.NameNotUnique", "Payment Method Name must be unique.");
}
