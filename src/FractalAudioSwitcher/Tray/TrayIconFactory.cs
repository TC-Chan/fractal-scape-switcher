using Microsoft.Win32;

namespace FractalAudioSwitcher.Tray;

internal static class TrayIconFactory
{
    public static Icon CreateThemeIcon()
    {
        var baseDirectory = AppContext.BaseDirectory;
        var blackPng = Path.Combine(baseDirectory, "Assets", "icon_black.png");
        var whiteIco = Path.Combine(baseDirectory, "Assets", "icon_white.ico");

        if (!IsDarkMode() && File.Exists(blackPng))
        {
            using var bitmap = new Bitmap(blackPng);
            var handle = bitmap.GetHicon();
            return Icon.FromHandle(handle);
        }

        if (File.Exists(whiteIco))
        {
            return new Icon(whiteIco);
        }

        return SystemIcons.Application;
    }

    public static bool IsDarkMode()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        var value = key?.GetValue("AppsUseLightTheme");
        return value is int intValue && intValue == 0;
    }
}
