using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Settings.Common;


namespace PharmaPOS.Application.Features.Settings.UploadMediaFile;

[AuthorizeCommand(Permissions = Permissions.Media.Upload)]
public record UploadMediaFileCommand(Stream FileStream, string OriginalFileName, long Length) : IRequest<ErrorOr<MediaUploadResponse>>;




