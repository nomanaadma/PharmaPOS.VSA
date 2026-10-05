using MediatR;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Settings.GetSettings;

public record GetSettingsQuery() : IRequest<SettingResponse>;
