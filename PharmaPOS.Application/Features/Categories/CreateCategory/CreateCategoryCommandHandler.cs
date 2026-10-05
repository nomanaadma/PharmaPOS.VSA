using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.Categories.Common;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.CategoryAggregate;

namespace PharmaPOS.Application.Features.Categories.CreateCategory;

public class CreateCategoryCommandHandler(
	ApplicationDbContext context,
	ILogger<CreateCategoryCommandHandler> logger) : IRequestHandler<CreateCategoryCommand, ErrorOr<Created>>
{
	public async Task<ErrorOr<Created>> Handle(CreateCategoryCommand command, CancellationToken ct)
	{
		var request = command.Request;

		if (await context.Categories.ExistsByNameAsync(request.Name, null, ct))
			return CategoryApplicationErrors.NameNotUnique;

		var categoryResult = Category.Create(request.Name);
		if (categoryResult.IsError)
			return categoryResult.Errors;

		var category = categoryResult.Value;
		context.Categories.Add(category);
		await context.SaveChangesAsync(ct);

		logger.LogInformation("Category {CategoryId} '{Name}' created", category.Id, category.Name);
		return Result.Created;
	}
}
