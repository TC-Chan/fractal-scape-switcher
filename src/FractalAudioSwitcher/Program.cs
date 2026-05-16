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

        ApplicationConfiguration.Initialize();
        Application.Run(new Tray.FractalApplicationContext());
    }    
}
