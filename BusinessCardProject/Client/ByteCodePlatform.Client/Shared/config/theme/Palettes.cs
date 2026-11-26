using MudBlazor;
namespace BusinessCardProject.Client.Shared.config.theme;

public static class Palettes
{
    // Component palette matches the application tokens in wwwroot/css/app.css.
    public static readonly PaletteLight Light = new()
    {
        Primary = "#5146d9",
        Secondary = "#647c3e",
        Background = "#f7f8f4",
        BackgroundGray = "#edf0e9",
        Surface = "#ffffff",
        TextPrimary = "#20232c",
        TextSecondary = "#676c79",
        AppbarText = "#20232c",
        AppbarBackground = "#f7f8f4",
        DrawerBackground = "#ffffff",
        DrawerText = "#20232c",
        DrawerIcon = "#676c79",
        LinesDefault = "#e1e4df",
        Divider = "#e1e4df",
        TableLines = "#e1e4df",
        GrayLight = "#e1e4df",
        GrayLighter = "#f7f8f4",
        Info = "#5146d9",
        Success = "#3d7c50",
        Warning = "#a86c25",
        Error = "#c83e50",
        OverlayDark = "#15181d80"
    };
    public static readonly PaletteDark Dark = new()
    {
        Primary = "#b4acff",
        PrimaryContrastText = "#201c36",
        Secondary = "#d9ef83",
        SecondaryContrastText = "#242b1d",
        Background = "#15181d",
        BackgroundGray = "#191d24",
        Surface = "#1e222a",
        TextPrimary = "#f0f2ec",
        TextSecondary = "#b0b5c3",
        AppbarText = "#f0f2ec",
        AppbarBackground = "#15181d",
        DrawerBackground = "#1e222a",
        DrawerText = "#f0f2ec",
        DrawerIcon = "#b0b5c3",
        LinesDefault = "#343944",
        Divider = "#343944",
        TableLines = "#343944",
        GrayLight = "#343944",
        GrayLighter = "#1e222a",
        ActionDefault = "#b0b5c3",
        ActionDisabled = "#b0b5c366",
        ActionDisabledBackground = "#343944",
        Info = "#b4acff",
        Success = "#91c89f",
        Warning = "#e6b574",
        Error = "#ff92a1",
        OverlayDark = "#00000080"
    };
}
