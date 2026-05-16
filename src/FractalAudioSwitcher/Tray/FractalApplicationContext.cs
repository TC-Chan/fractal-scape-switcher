using FractalAudioSwitcher.Audio;
using FractalAudioSwitcher.Configuration;
using FractalAudioSwitcher.Hid;
using FractalAudioSwitcher.Logging;
using FractalAudioSwitcher.Notifications;
using FractalAudioSwitcher.Startup;
using FractalAudioSwitcher.Switching;
using Microsoft.Win32;

namespace FractalAudioSwitcher.Tray;

internal sealed class FractalApplicationContext : ApplicationContext
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ToolStripMenuItem _statusItem;
    private readonly AppSettingsStore _settingsStore;
    private readonly AppSettings _settings;
    private readonly AppLogger _logger;
    private readonly CoreAudioController _audio;
    private readonly SwitchCoordinator _coordinator;
    private readonly ToolStripMenuItem _startupItem;
    private Icon? _currentIcon;

    public FractalApplicationContext()
    {
        _settingsStore = AppSettingsStore.CreateDefault();
        _settings = _settingsStore.Load();

        var logDirectory = _settings.LogDirectory;
        if (string.IsNullOrWhiteSpace(logDirectory))
        {
            logDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FractalAudioSwitcher",
                "logs");
        }

        _logger = new AppLogger(logDirectory);
        _logger.Info("Application starting. config=" + _settingsStore.Path + " log=" + _logger.LogPath);

        _statusItem = new ToolStripMenuItem("Device: Unknown") { Enabled = false };
        _startupItem = new ToolStripMenuItem("Start with Windows", null, (_, _) => ToggleStartup())
        {
            Checked = StartupManager.IsEnabled(),
            CheckOnClick = false
        };
        var exitItem = new ToolStripMenuItem("Exit", null, (_, _) => ExitThread());
        var menu = new ContextMenuStrip();
        menu.Items.Add(_statusItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exitItem);

        _notifyIcon = new NotifyIcon
        {
            ContextMenuStrip = menu,
            Text = "Fractal Audio Switcher",
            Visible = true
        };
        RefreshTrayIcon();

        var notifications = new NotificationService(_notifyIcon);
        var hidPoller = new FractalHidPoller(_settings, _logger);
        _audio = new CoreAudioController(_settings, _settingsStore, _logger);
        _coordinator = new SwitchCoordinator(_settings, _logger, hidPoller, _audio, notifications, OnStatusChanged);
        _coordinator.Start();

        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    private void OnStatusChanged(HeadsetStatus status)
    {
        if (_notifyIcon.ContextMenuStrip?.InvokeRequired == true)
        {
            _notifyIcon.ContextMenuStrip.BeginInvoke(() => OnStatusChanged(status));
            return;
        }

        _statusItem.Text = "Device: " + status.DisplayText;
        _notifyIcon.Text = "Fractal Audio Switcher - " + status.DisplayText;
    }

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category is UserPreferenceCategory.General or UserPreferenceCategory.VisualStyle)
        {
            RefreshTrayIcon();
        }
    }

    private void RefreshTrayIcon()
    {
        var nextIcon = TrayIconFactory.CreateThemeIcon();
        _notifyIcon.Icon = nextIcon;
        _currentIcon?.Dispose();
        _currentIcon = nextIcon;
    }

    private void ToggleStartup()
    {
        try
        {
            if (StartupManager.IsEnabled())
            {
                StartupManager.Disable();
                _startupItem.Checked = false;
                _logger.Info("Start with Windows disabled.");
            }
            else
            {
                StartupManager.Enable();
                _startupItem.Checked = true;
                _logger.Info("Start with Windows enabled.");
            }
        }
        catch (Exception ex)
        {
            _logger.Error("Could not update Start with Windows setting.", ex);
            MessageBox.Show(
                "Could not update Start with Windows.",
                "Fractal Audio Switcher",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _startupItem.Checked = StartupManager.IsEnabled();
        }
    }

    protected override void ExitThreadCore()
    {
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        _coordinator.Dispose();
        _audio.Dispose();
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _currentIcon?.Dispose();
        _logger.Info("Application exiting.");
        _logger.Dispose();
        base.ExitThreadCore();
    }
}
