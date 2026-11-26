using BusinessCardProject.Client.Entities.user.model;
using Microsoft.AspNetCore.Components;
using MudBlazor;
namespace BusinessCardProject.Client.Features.toggle_theme.ui;

public partial class ThemeToggle : IDisposable
{
    [Inject] private UserSettingService UserSettingService { get; set; } = null!;
    protected override void OnInitialized() => UserSettingService.OnChange += StateHasChanged;
    private async Task ToggleTheme()
    {
        UserSettingService.Settings.IsDark = !UserSettingService.Settings.IsDark;
        await UserSettingService.Save();
    }
    private string ButtonIcon => UserSettingService.Settings.IsDark ? Icons.Material.Filled.WbSunny : Icons.Material.Outlined.DarkMode;
    public void Dispose() => UserSettingService.OnChange -= StateHasChanged;
}
