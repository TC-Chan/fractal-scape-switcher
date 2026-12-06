using Microsoft.Win32;
using System.Runtime.InteropServices;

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
            return CreateBitmapIcon(blackPng);
        }

        if (File.Exists(whiteIco))
        {
            return new Icon(whiteIco);
        }

        return SystemIcons.Application;
    }

    private static Icon CreateBitmapIcon(string path)
    {
        using var bitmap = new Bitmap(path);
        var handle = bitmap.GetHicon();
        try
        {
            using var borrowedIcon = Icon.FromHandle(handle);
            return (Icon)borrowedIcon.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    public static bool IsDarkMode()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        var value = key?.GetValue("AppsUseLightTheme");
        return value is int intValue && intValue == 0;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr icon);
}
