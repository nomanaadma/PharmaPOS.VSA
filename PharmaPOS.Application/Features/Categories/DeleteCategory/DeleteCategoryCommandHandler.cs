using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.CategoryAggregate;
using PharmaPOS.Domain.Common.Errors;

namespace PharmaPOS.Application.Features.Categories.DeleteCategory;

public class DeleteCategoryCommandHandler(
	ApplicationDbContext context,
	ILogger<DeleteCategoryCommandHandler> logger) : IRequestHandler<DeleteCategoryCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeleteCategoryCommand command, CancellationToken ct)
	{
		var category = await context.Categories.FindAsync([command.Id], ct);
		if (category == null)
			return CommonErrors<Category>.NotFound(command.Id);

		context.Categories.Remove(category);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Category {CategoryId} deleted", command.Id);
		return Result.Deleted;
	}
}
