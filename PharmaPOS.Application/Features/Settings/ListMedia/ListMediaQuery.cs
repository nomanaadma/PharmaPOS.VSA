using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Domain.MediaAggregate;

namespace PharmaPOS.Application.Features.Settings.ListMedia;

[AuthorizeCommand(Permissions = Permissions.Media.List)]
public record ListMediaQuery() : IRequest<List<Media>>;
