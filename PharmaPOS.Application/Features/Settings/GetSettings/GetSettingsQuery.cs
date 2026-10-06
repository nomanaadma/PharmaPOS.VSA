using MediatR;
using PharmaPOS.Application.Features.Settings.Common;


namespace PharmaPOS.Application.Features.Settings.GetSettings;

public record GetSettingsQuery() : IRequest<SettingResponse>;




