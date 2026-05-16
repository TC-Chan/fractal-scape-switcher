namespace FractalAudioSwitcher.Hid;

internal enum HeadsetState
{
    Unknown,
    Off,
    On
}

internal sealed record HeadsetStatus(HeadsetState State, string Reason, byte[]? RawReport)
{
    public string DisplayText => State switch
    {
        HeadsetState.On => "On",
        HeadsetState.Off => "Off",
        _ => "Unknown"
    };
}
