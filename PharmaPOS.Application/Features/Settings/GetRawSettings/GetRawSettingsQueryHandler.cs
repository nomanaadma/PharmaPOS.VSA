using Mapster;
using MediatR;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Contracts.Responses;

using PharmaPOS.Application.Features.Settings.Common;
using PharmaPOS.Application.Persistence;

namespace PharmaPOS.Application.Features.Settings.GetRawSettings;

public class GetRawSettingsQueryHandler(
	ApplicationDbContext context) : IRequestHandler<GetRawSettingsQuery, SettingResponse?>
{
	public async Task<SettingResponse?> Handle(GetRawSettingsQuery query, CancellationToken ct)
	{
		var settings = await context.Settings.GetRawSettingsAsync(ct);
		var settingResponse = settings?.Adapt<SettingResponse>();
		return settingResponse;
	}
}
