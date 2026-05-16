using FractalAudioSwitcher.Audio;
using FractalAudioSwitcher.Configuration;
using FractalAudioSwitcher.Hid;
using FractalAudioSwitcher.Logging;

namespace FractalAudioSwitcher;

internal static class DiagnosticsRunner
{
    public static async Task<int> RunAsync(string[] args)
    {
        var settingsStore = AppSettingsStore.CreateDefault();
        var settings = settingsStore.Load();
        var logDirectory = settings.LogDirectory;
        if (string.IsNullOrWhiteSpace(logDirectory))
        {
            logDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FractalAudioSwitcher",
                "logs");
        }

        using var logger = new AppLogger(logDirectory);
        logger.Info("Diagnostic run starting.");
        Console.WriteLine("Log: " + logger.LogPath);

        using var audio = new CoreAudioController(settings, settingsStore, logger);
        if (args.Contains("--test-switch-current-defaults", StringComparer.OrdinalIgnoreCase))
        {
            PrintDefaults(audio);
            logger.Info("Default endpoint diagnostic finished.");
            return 0;
        }

        var testSwitchIndex = Array.FindIndex(args, value => value.Equals("--test-switch", StringComparison.OrdinalIgnoreCase));
        if (testSwitchIndex >= 0)
        {
            var hint = testSwitchIndex + 1 < args.Length ? args[testSwitchIndex + 1] : "";
            return RunSwitchDiagnostic(audio, logger, hint);
        }

        foreach (var endpoint in audio.EnumerateRenderEndpoints())
        {
            Console.WriteLine("{0} | {1} | ConsoleDefault={2} | MultimediaDefault={3}",
                endpoint.State,
                endpoint.FriendlyName,
                endpoint.IsConsoleDefault,
                endpoint.IsMultimediaDefault);
        }

        var hid = new FractalHidPoller(settings, logger);
        var status = await hid.PollAsync(CancellationToken.None).ConfigureAwait(false);
        Console.WriteLine("Headset: " + status.DisplayText + " | " + status.Reason);
        logger.Info("Diagnostic run finished with headset state " + status.State);
        return 0;
    }

    private static void PrintDefaults(CoreAudioController audio)
    {
        PrintDefault(audio, ERole.eConsole);
        PrintDefault(audio, ERole.eMultimedia);
        PrintDefault(audio, ERole.eCommunications);
    }

    private static void PrintDefault(CoreAudioController audio, ERole role)
    {
        var endpoint = audio.GetDefaultRenderEndpoint(role);
        if (endpoint is null)
        {
            Console.WriteLine(role + ": <none>");
            return;
        }

        Console.WriteLine(role + ": " + endpoint.FriendlyName + " | " + endpoint.Id);
    }

    private static int RunSwitchDiagnostic(CoreAudioController audio, AppLogger logger, string hint)
    {
        if (string.IsNullOrWhiteSpace(hint))
        {
            Console.Error.WriteLine("Missing endpoint name hint. Example: --test-switch Fractal");
            return 2;
        }

        Console.WriteLine("Before:");
        PrintDefaults(audio);

        var endpoint = audio.EnumerateRenderEndpoints()
            .Where(candidate => candidate.State == DeviceState.Active)
            .FirstOrDefault(candidate => candidate.FriendlyName.Contains(hint, StringComparison.OrdinalIgnoreCase));

        if (endpoint is null)
        {
            Console.Error.WriteLine("No active render endpoint matched: " + hint);
            logger.Warn("Switch diagnostic found no endpoint for hint=" + hint);
            return 3;
        }

        Console.WriteLine("Attempting switch to: " + endpoint.FriendlyName);
        var result = audio.SetDefaultRenderEndpoint(endpoint);
        Console.WriteLine("Console HRESULT: 0x" + result.ConsoleHResult.ToString("X8"));
        Console.WriteLine("Multimedia HRESULT: 0x" + result.MultimediaHResult.ToString("X8"));
        Console.WriteLine("Console verified: " + result.ConsoleVerified);
        Console.WriteLine("Multimedia verified: " + result.MultimediaVerified);

        Console.WriteLine("After:");
        PrintDefaults(audio);

        if (result.Success)
        {
            Console.WriteLine("Switch diagnostic succeeded.");
            logger.Info("Switch diagnostic succeeded target=" + endpoint.FriendlyName);
            return 0;
        }

        Console.Error.WriteLine("Switch diagnostic failed: " + result.ShortError);
        logger.Warn("Switch diagnostic failed target=" + endpoint.FriendlyName + " details=" + result.ShortError);
        return 4;
    }
}
