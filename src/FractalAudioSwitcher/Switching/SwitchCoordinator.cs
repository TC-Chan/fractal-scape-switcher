using FractalAudioSwitcher.Audio;
using FractalAudioSwitcher.Configuration;
using FractalAudioSwitcher.Hid;
using FractalAudioSwitcher.Logging;
using FractalAudioSwitcher.Notifications;

namespace FractalAudioSwitcher.Switching;

internal sealed class SwitchCoordinator : IDisposable
{
    private readonly AppSettings _settings;
    private readonly AppLogger _logger;
    private readonly FractalHidPoller _hidPoller;
    private readonly CoreAudioController _audio;
    private readonly NotificationService _notifications;
    private readonly Action<HeadsetStatus> _statusChanged;
    private readonly DebouncedStateTracker _debouncer;
    private readonly CancellationTokenSource _stopping = new();
    private Task? _loop;
    private HeadsetState _lastActedState = HeadsetState.Unknown;
    private HeadsetState? _lastLoggedState;
    private string? _lastLoggedReason;

    public SwitchCoordinator(
        AppSettings settings,
        AppLogger logger,
        FractalHidPoller hidPoller,
        CoreAudioController audio,
        NotificationService notifications,
        Action<HeadsetStatus> statusChanged)
    {
        _settings = settings;
        _logger = logger;
        _hidPoller = hidPoller;
        _audio = audio;
        _notifications = notifications;
        _statusChanged = statusChanged;
        _debouncer = new DebouncedStateTracker(TimeSpan.FromMilliseconds(_settings.DebounceMs));
    }

    public void Start()
    {
        _loop = Task.Run(RunAsync);
    }

    private async Task RunAsync()
    {
        _logger.Info("Switch coordinator started. dryRun=" + _settings.DryRun +
            " pollIntervalMs=" + _settings.PollIntervalMs +
            " debounceMs=" + _settings.DebounceMs);

        LogAudioEndpoints();

        // Respect an already selected speaker before the first Off state can use an old saved ID.
        try
        {
            _audio.CaptureCurrentDefaultAsRestoreEndpoint();
        }
        catch (Exception ex)
        {
            _logger.Error("Could not refresh restore endpoint at startup", ex);
        }

        while (!_stopping.IsCancellationRequested)
        {
            try
            {
                var status = await _hidPoller.PollAsync(_stopping.Token).ConfigureAwait(false);
                _statusChanged(status);
                LogObservedStatus(status);

                if (_debouncer.Update(status.State, DateTimeOffset.Now, out var stableState))
                {
                    await HandleStableStateAsync(stableState, status.Reason).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (_stopping.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.Error("Switch loop error", ex);
            }

            try
            {
                await Task.Delay(_settings.PollIntervalMs, _stopping.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (_stopping.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private void LogObservedStatus(HeadsetStatus status)
    {
        if (status.State == _lastLoggedState && status.Reason == _lastLoggedReason)
        {
            return;
        }

        _logger.Info("Observed headset state=" + status.State + " reason=" + status.Reason);
        _lastLoggedState = status.State;
        _lastLoggedReason = status.Reason;
    }

    private Task HandleStableStateAsync(HeadsetState state, string reason)
    {
        if (state == _lastActedState)
        {
            _logger.Info("Skipping switch because acted state is unchanged: " + state);
            return Task.CompletedTask;
        }

        var success = false;
        if (state == HeadsetState.On)
        {
            success = SwitchToHeadset(reason);
        }
        else if (state == HeadsetState.Off)
        {
            success = SwitchToRestoreTarget(reason);
        }

        if (success)
        {
            _lastActedState = state;
        }

        return Task.CompletedTask;
    }

    private bool SwitchToHeadset(string reason)
    {
        var headset = _audio.FindHeadsetEndpoint();
        if (headset is null)
        {
            _logger.Warn("Cannot switch to headset; no matching active render endpoint found.");
            _notifications.Warning("Fractal Scape not found");
            return false;
        }

        _audio.CaptureRestoreEndpointBeforeSwitch(headset);
        return SwitchToEndpoint(headset, "headphone on: " + reason, notify: true);
    }

    private bool SwitchToRestoreTarget(string reason)
    {
        if (!_audio.HasRestoreEndpointConfigured())
        {
            _audio.CaptureCurrentDefaultAsRestoreEndpoint();
            _logger.Info("No restore endpoint existed yet; captured current default or skipped initial Off without warning.");
            return true;
        }

        var restore = _audio.GetRestoreEndpoint();
        if (restore is null || restore.State != DeviceState.Active)
        {
            var name = restore?.FriendlyName ?? _settings.RestoreEndpointNameHint ?? "Original output device";
            _logger.Warn("Restore endpoint is unavailable. Keeping Fractal Scape active. target=" + name);
            _notifications.RestoreFailed(name);
            return false;
        }

        return SwitchToEndpoint(restore, "headphone off: " + reason, notify: true);
    }

    private bool SwitchToEndpoint(AudioEndpoint endpoint, string reason, bool notify)
    {
        if (_audio.IsDefault(endpoint))
        {
            _logger.Info("Skipping switch; endpoint is already default: " + endpoint.FriendlyName);
            return true;
        }

        _logger.Info("Switch decision target=" + endpoint.FriendlyName + " reason=" + reason);
        if (_settings.DryRun)
        {
            _logger.Info("Dry-run mode: would switch to " + endpoint.FriendlyName);
            return true;
        }

        try
        {
            var result = _audio.SetDefaultRenderEndpoint(endpoint);
            if (!result.Success)
            {
                _logger.Warn("Switch attempt failed target=" + endpoint.FriendlyName + " details=" + result.ShortError);
                _notifications.SwitchAttemptFailed(endpoint.FriendlyName);
                return false;
            }

            _logger.Info("Switched default render endpoint to " + endpoint.FriendlyName);
            if (notify)
            {
                _notifications.Switched(endpoint.FriendlyName);
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.Error("Switch attempt threw for target=" + endpoint.FriendlyName, ex);
            _notifications.SwitchAttemptFailed(endpoint.FriendlyName);
            return false;
        }
    }

    private void LogAudioEndpoints()
    {
        foreach (var endpoint in _audio.EnumerateRenderEndpoints())
        {
            _logger.Info("Audio endpoint name=" + endpoint.FriendlyName +
                " state=" + endpoint.State +
                " consoleDefault=" + endpoint.IsConsoleDefault +
                " multimediaDefault=" + endpoint.IsMultimediaDefault +
                " id=" + endpoint.Id);
        }
    }

    public void Dispose()
    {
        _stopping.Cancel();
        try
        {
            _loop?.Wait(TimeSpan.FromSeconds(2));
        }
        catch
        {
            // Shutdown best effort only.
        }

        _stopping.Dispose();
    }
}
