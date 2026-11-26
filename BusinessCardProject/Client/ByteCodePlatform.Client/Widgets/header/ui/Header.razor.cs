using BusinessCardProject.Client.Entities.user.model;
using Microsoft.AspNetCore.Components;
namespace BusinessCardProject.Client.Widgets.header.ui;

public partial class Header
{
    [Inject] private UserSettingService UserSettingService { get; set; } = null!;
    private void ToggleDrawer()
    {
        UserSettingService.Settings.IsDrawerOpen = !UserSettingService.Settings.IsDrawerOpen;
        UserSettingService.NotifyStateChanged();
    }
}
