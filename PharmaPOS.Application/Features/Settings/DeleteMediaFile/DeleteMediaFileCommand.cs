using ErrorOr;
using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Settings.DeleteMediaFile;

[AuthorizeCommand(Permissions = Permissions.Media.Delete)]
public record DeleteMediaFileCommand(int Id, string Name) : IRequest<ErrorOr<Deleted>>;
