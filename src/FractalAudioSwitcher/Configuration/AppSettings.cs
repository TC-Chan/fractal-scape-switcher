namespace FractalAudioSwitcher.Configuration;

internal sealed class AppSettings
{
    public bool DryRun { get; set; } = false;
    public int PollIntervalMs { get; set; } = 1500;
    public int HidReadTimeoutMs { get; set; } = 500;
    public int DebounceMs { get; set; } = 500;
    public string? HeadsetEndpointId { get; set; }
    public string HeadsetEndpointNameHint { get; set; } = "Fractal";
    public string? RestoreEndpointId { get; set; }
    public string? RestoreEndpointNameHint { get; set; }
    public string? LogDirectory { get; set; }
}
