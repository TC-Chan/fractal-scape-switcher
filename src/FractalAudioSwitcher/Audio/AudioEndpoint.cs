namespace FractalAudioSwitcher.Audio;

internal sealed record AudioEndpoint(string Id, string FriendlyName, DeviceState State, bool IsConsoleDefault, bool IsMultimediaDefault);

internal enum DeviceState : uint
{
    Unknown = 0,
    Active = 0x00000001,
    Disabled = 0x00000002,
    NotPresent = 0x00000004,
    Unplugged = 0x00000008,
    All = 0x0000000F
}

internal enum EDataFlow
{
    eRender = 0,
    eCapture = 1,
    eAll = 2
}

internal enum ERole
{
    eConsole = 0,
    eMultimedia = 1,
    eCommunications = 2
}
