using BusinessCardProject.Client.Entities.user.model;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
namespace BusinessCardProject.Client.Widgets.navigation.ui;

public partial class Sidebar : IDisposable
{
    [Inject] private UserSettingService UserSettingService { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    protected override void OnInitialized()
    {
        UserSettingService.Settings.IsDrawerOpen = false;
        UserSettingService.OnChange += StateHasChanged;
        Navigation.LocationChanged += OnLocationChanged;
    }
    private void SetOpen(bool open)
    {
        UserSettingService.Settings.IsDrawerOpen = open;
        UserSettingService.NotifyStateChanged();
    }
    private void Close() => SetOpen(false);
    private void OnLocationChanged(object? sender, LocationChangedEventArgs args) => Close();
    public void Dispose()
    {
        UserSettingService.OnChange -= StateHasChanged;
        Navigation.LocationChanged -= OnLocationChanged;
    }
}
