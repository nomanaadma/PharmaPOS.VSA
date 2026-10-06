namespace PharmaPOS.Application.Features.Billings.Common;

public record BillingItemBatchesRequest(
	int Id,
	decimal Qty,
	decimal Sold,
	string Batch
);

