using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.Features.Settings.Common;
using PharmaPOS.Application.Interfaces;

using PharmaPOS.Application.Persistence;
namespace PharmaPOS.Application.Features.Settings.DeleteMediaFile;

public class DeleteMediaFileCommandHandler(
	ApplicationDbContext context,
	IFilePathProvider pathProvider) : IRequestHandler<DeleteMediaFileCommand, ErrorOr<Deleted>>
{
	public async Task<ErrorOr<Deleted>> Handle(DeleteMediaFileCommand command, CancellationToken ct)
	{
		var media = await context.Media.FirstOrDefaultAsync(m => m.Id == command.Id && m.Filename == command.Name, ct);
		if (media == null)
			return
				SettingsApplicationErrors.NotFound;

		var filePath = pathProvider.GetUploadsFilePath(command.Name);
		if (File.Exists(filePath))
		{
			try
			{
				File.Delete(filePath);
			}
			catch (Exception ex)
			{
				return SettingsApplicationErrors.CannotDelete(command.Name, ex.Message);
			}
		}

		context.Media.Remove(media);
		await context.SaveChangesAsync(ct);

		return Result.Deleted;
	}
}



