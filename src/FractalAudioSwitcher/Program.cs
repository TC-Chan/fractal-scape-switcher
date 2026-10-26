using System.Security.Principal;

namespace FractalAudioSwitcher;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Contains("--diagnose", StringComparer.OrdinalIgnoreCase) ||
            args.Contains("--test-switch", StringComparer.OrdinalIgnoreCase) ||
            args.Contains("--test-switch-current-defaults", StringComparer.OrdinalIgnoreCase))
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Environment.ExitCode = DiagnosticsRunner.RunAsync(args).GetAwaiter().GetResult();
            return;
        }

        using var identity = WindowsIdentity.GetCurrent();
        var userId = identity.User!.Value;
        using var instanceMutex = new Mutex(true, @"Local\FractalAudioSwitcher-" + userId, out var firstInstance);
        if (!firstInstance)
        {
            return;
        }

        try
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Tray.FractalApplicationContext());
        }
        finally
        {
            instanceMutex.ReleaseMutex();
        }
    }
}
