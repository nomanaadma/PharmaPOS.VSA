using ErrorOr;
using MediatR;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Domain.CategoryAggregate;
using PharmaPOS.Domain.Common.Errors;

namespace PharmaPOS.Application.Features.Categories.DeleteCategory;

public class DeleteCategoryCommandHandler(
	ApplicationDbContext context) : IRequestHandler<DeleteCategoryCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeleteCategoryCommand command, CancellationToken ct)
	{
		var category = await context.Categories.FindAsync([command.Id], ct);
		if (category == null)
			return CommonErrors<Category>.NotFound(command.Id);

		context.Categories.Remove(category);
		await context.SaveChangesAsync(ct);
		return Result.Deleted;
	}
}

