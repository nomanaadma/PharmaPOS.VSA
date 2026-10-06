using PharmaPOS.Domain.Common.Enums;

namespace PharmaPOS.Domain.PaymentMethodAggregate;

public record PaymentMethodFields(string Name, Status Status);
