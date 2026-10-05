using ErrorOr;
using MediatR;
using PharmaPOS.Contracts.Requests;

namespace PharmaPOS.Application.Features.Settings.UpdateSettings;

public record UpdateSettingsCommand(SettingRequest Request) : IRequest<ErrorOr<Updated>>;
