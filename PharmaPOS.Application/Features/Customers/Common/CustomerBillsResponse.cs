namespace PharmaPOS.Application.Features.Customers.Common;

public record CustomerBillsResponse(
	int Id,
	decimal Amount,
	DateTime BillDate
);

