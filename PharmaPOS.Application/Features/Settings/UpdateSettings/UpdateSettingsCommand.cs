using ErrorOr;
using MediatR;
using PharmaPOS.Application.Features.Settings.Common;


namespace PharmaPOS.Application.Features.Settings.UpdateSettings;

public record UpdateSettingsCommand(SettingRequest Request) : IRequest<ErrorOr<Updated>>;




