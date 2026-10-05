using MediatR;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Settings.GetRawSettings;

public record GetRawSettingsQuery() : IRequest<SettingResponse?>;
