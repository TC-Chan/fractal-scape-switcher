using FractalAudioSwitcher.Hid;

namespace FractalAudioSwitcher.Switching;

internal sealed class DebouncedStateTracker
{
    private readonly TimeSpan _debounce;
    private HeadsetState _candidate = HeadsetState.Unknown;
    private HeadsetState _stable = HeadsetState.Unknown;
    private DateTimeOffset _candidateSince = DateTimeOffset.MinValue;

    public DebouncedStateTracker(TimeSpan debounce)
    {
        _debounce = debounce;
    }

    public HeadsetState StableState => _stable;

    public bool Update(HeadsetState observed, DateTimeOffset now, out HeadsetState stableState)
    {
        stableState = _stable;
        if (observed == HeadsetState.Unknown)
        {
            return false;
        }

        if (observed != _candidate)
        {
            _candidate = observed;
            _candidateSince = now;
            return false;
        }

        if (_stable != observed && now - _candidateSince >= _debounce)
        {
            _stable = observed;
            stableState = _stable;
            return true;
        }

        return false;
    }
}
