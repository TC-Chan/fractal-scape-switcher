namespace FractalAudioSwitcher.Notifications;

internal sealed class NotificationService
{
    private readonly NotifyIcon _notifyIcon;

    public NotificationService(NotifyIcon notifyIcon)
    {
        _notifyIcon = notifyIcon;
    }

    public void Switched(string outputDeviceName)
    {
        Show("Audio Device Switched to: " + outputDeviceName);
    }

    public void RestoreFailed(string originalDeviceName)
    {
        Show("Audio Device Switch Failed: " + originalDeviceName + " is unavailable.");
    }

    public void SwitchAttemptFailed(string targetDeviceName)
    {
        Show("Audio Device Switch Failed: Windows rejected the request.");
    }

    public void Warning(string message)
    {
        Show(message);
    }

    private void Show(string message)
    {
        _notifyIcon.BalloonTipTitle = "Fractal Audio Switcher";
        _notifyIcon.BalloonTipText = message;
        _notifyIcon.BalloonTipIcon = ToolTipIcon.None;
        // Modern Windows controls the actual display time through system settings.
        _notifyIcon.ShowBalloonTip(1500);
    }
}
