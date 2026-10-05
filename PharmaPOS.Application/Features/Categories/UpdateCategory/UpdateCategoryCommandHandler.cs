using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.Categories.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.CategoryAggregate;
using PharmaPOS.Domain.Common.Errors;

namespace PharmaPOS.Application.Features.Categories.UpdateCategory;

public class UpdateCategoryCommandHandler(
	ApplicationDbContext context,
	ILogger<UpdateCategoryCommandHandler> logger) : IRequestHandler<UpdateCategoryCommand, ErrorOr<Updated>>
{
	public async Task<ErrorOr<Updated>> Handle(UpdateCategoryCommand command, CancellationToken ct)
	{
		var request = command.Request;

		var category = await context.Categories.FindAsync([command.Id], ct);
		if (category == null)
			return CommonErrors<Category>.NotFound(command.Id);

		if (await context.Categories.ExistsByNameAsync(request.Name, command.Id, ct))
			return CategoryApplicationErrors.NameNotUnique;

		var updateResult = category.Update(request.Name);
		if (updateResult.IsError)
			return updateResult.Errors;

		context.Categories.Update(category);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Category {CategoryId} updated", command.Id);
		return Result.Updated;
	}
}
