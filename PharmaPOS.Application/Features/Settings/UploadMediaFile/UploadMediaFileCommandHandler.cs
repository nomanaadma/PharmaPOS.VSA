using ErrorOr;
using MediatR;
using PharmaPOS.Application.Features.Settings.Common;
using PharmaPOS.Application.Helpers;
using PharmaPOS.Application.Interfaces;


using PharmaPOS.Domain.MediaAggregate;
using PharmaPOS.Application.Persistence;

namespace PharmaPOS.Application.Features.Settings.UploadMediaFile;

public class UploadMediaFileCommandHandler(
	ApplicationDbContext context,
	IFilePathProvider pathProvider) : IRequestHandler<UploadMediaFileCommand, ErrorOr<MediaUploadResponse>>
{
	public async Task<ErrorOr<MediaUploadResponse>> Handle(UploadMediaFileCommand command, CancellationToken ct)
	{
		var ext = Path.GetExtension(command.OriginalFileName).TrimStart('.').ToLower();
		var uniqueId = Guid.NewGuid().ToString("N")[..8];
		var fileName = $"media-{uniqueId}.{ext}";
		var filePath = pathProvider.GetUploadsFilePath(fileName);

		await using (var destinationStream = new FileStream(filePath, FileMode.Create))
		{
			await command.FileStream.CopyToAsync(destinationStream, ct);
		}

		var mediaResult = Media.Create(fileName, ext, DateTime.UtcNow);
		if (mediaResult.IsError)
			return mediaResult.Errors;

		var media = mediaResult.Value;
		await context.Media.AddAsync(media, ct);
		await context.SaveChangesAsync(ct);

		var (width, height) = ImageHelper.GetImageDimensions(filePath);

		return new MediaUploadResponse(media.Id, media.Filename, width, height);
	}
}






