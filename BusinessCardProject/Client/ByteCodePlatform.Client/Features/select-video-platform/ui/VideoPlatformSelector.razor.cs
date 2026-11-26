using BusinessCardProject.Client.Entities.user.model;
using Microsoft.AspNetCore.Components;
namespace BusinessCardProject.Client.Features.select_video_platform.ui;

public partial class VideoPlatformSelector
{
    [Inject] private UserSettingService UserSettingService { get; set; } = null!;
    private int SelectedPlatform => UserSettingService.Settings.VideoPlatform?.Platform ?? 0;
    private async Task SelectPlatform(int index)
    {
        UserSettingService.Settings.VideoPlatform ??= new();
        UserSettingService.Settings.VideoPlatform.SetPlatform(index);
        await UserSettingService.Save();
    }
}
