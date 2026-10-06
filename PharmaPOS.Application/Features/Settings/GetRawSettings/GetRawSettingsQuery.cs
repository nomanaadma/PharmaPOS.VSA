using MediatR;
using PharmaPOS.Application.Features.Settings.Common;

namespace PharmaPOS.Application.Features.Settings.GetRawSettings;

public record GetRawSettingsQuery() : IRequest<SettingResponse?>;




