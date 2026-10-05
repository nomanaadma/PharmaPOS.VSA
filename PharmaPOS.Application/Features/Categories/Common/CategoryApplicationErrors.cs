using ErrorOr;

namespace PharmaPOS.Application.Features.Categories.Common;


public static class CategoryApplicationErrors
{

	public static readonly Error NameNotUnique =
		Error.Conflict("Category.NameNotUnique", "Category Name must be unique.");
}
