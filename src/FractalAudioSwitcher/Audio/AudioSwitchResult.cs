namespace FractalAudioSwitcher.Audio;

internal sealed record AudioSwitchResult(
    bool Success,
    AudioEndpoint Target,
    int ConsoleHResult,
    int MultimediaHResult,
    bool ConsoleVerified,
    bool MultimediaVerified)
{
    public string ShortError
    {
        get
        {
            if (Success)
            {
                return "";
            }

            return "Console=0x" + ConsoleHResult.ToString("X8") +
                " Multimedia=0x" + MultimediaHResult.ToString("X8") +
                " ConsoleVerified=" + ConsoleVerified +
                " MultimediaVerified=" + MultimediaVerified;
        }
    }
}
