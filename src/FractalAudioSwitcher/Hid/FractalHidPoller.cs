using FractalAudioSwitcher.Configuration;
using FractalAudioSwitcher.Logging;
using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace FractalAudioSwitcher.Hid;

internal sealed class FractalHidPoller
{
    private const ushort VendorId = 0x36BC;
    private const ushort ProductId = 0x0001;
    private const uint GenericRead = 0x80000000;
    private const uint GenericWrite = 0x40000000;
    private const uint FileShareRead = 0x00000001;
    private const uint FileShareWrite = 0x00000002;
    private const uint OpenExisting = 3;
    private const uint FileAttributeNormal = 0x00000080;
    private const uint FileFlagOverlapped = 0x40000000;

    private readonly AppSettings _settings;
    private readonly AppLogger _logger;
    private readonly HidDeviceEnumerator _enumerator = new();
    private HidDeviceInfo? _lastLoggedInterface;

    public FractalHidPoller(AppSettings settings, AppLogger logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public async Task<HeadsetStatus> PollAsync(CancellationToken cancellationToken)
    {
        var devices = _enumerator.Enumerate()
            .Where(device => device.VendorId == VendorId && device.ProductId == ProductId)
            .ToList();

        if (devices.Count == 0)
        {
            _lastLoggedInterface = null;
            return new HeadsetStatus(HeadsetState.Off, "Fractal Scape dongle HID device is gone.", null);
        }

        var selected = devices
            .OrderByDescending(IsPreferredStatusInterface)
            .ThenByDescending(device => device.InputReportByteLength.GetValueOrDefault())
            .First();

        LogSelectedInterface(selected);

        try
        {
            var response = await SendStatusPollAsync(selected, cancellationToken).ConfigureAwait(false);
            return Classify(response);
        }
        catch (TimeoutException ex)
        {
            _logger.Warn("HID status poll timed out: " + ex.Message);
            return new HeadsetStatus(HeadsetState.Off, "F1 21 status poll timed out.", null);
        }
        catch (Exception ex)
        {
            _logger.Warn("HID status poll failed: " + ex.Message);
            return new HeadsetStatus(HeadsetState.Unknown, "HID status poll failed: " + ex.Message, null);
        }
    }

    private void LogSelectedInterface(HidDeviceInfo selected)
    {
        if (selected == _lastLoggedInterface)
        {
            return;
        }

        _logger.Info("Selected HID interface usagePage=" + FormatHex(selected.UsagePage) +
            " usage=" + FormatHex(selected.Usage) +
            " input=" + selected.InputReportByteLength +
            " output=" + selected.OutputReportByteLength +
            " path=" + selected.DevicePath);
        _lastLoggedInterface = selected;
    }

    private static int IsPreferredStatusInterface(HidDeviceInfo device)
    {
        return device.UsagePage == 0xFF00 &&
            device.Usage == 0x0001 &&
            device.InputReportByteLength == 64 &&
            device.OutputReportByteLength == 64
            ? 1
            : 0;
    }

    private async Task<byte[]> SendStatusPollAsync(HidDeviceInfo device, CancellationToken cancellationToken)
    {
        using var handle = CreateFile(
            device.DevicePath,
            GenericRead | GenericWrite,
            FileShareRead | FileShareWrite,
            IntPtr.Zero,
            OpenExisting,
            FileAttributeNormal | FileFlagOverlapped,
            IntPtr.Zero);

        if (handle.IsInvalid)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Could not open HID interface");
        }

        var reportLength = Math.Max(64, (int)device.OutputReportByteLength.GetValueOrDefault(64));
        var request = new byte[reportLength];
        request[0] = 0x02;
        request[1] = 0xF1;
        request[2] = 0x21;

        await using var stream = new FileStream(handle, FileAccess.ReadWrite, 64, isAsync: true);
        await stream.WriteAsync(request, cancellationToken).ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_settings.HidReadTimeoutMs);

        var inputLength = Math.Max(64, (int)device.InputReportByteLength.GetValueOrDefault(64));
        var buffer = new byte[inputLength];
        try
        {
            var read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), timeout.Token).ConfigureAwait(false);
            if (read <= 0)
            {
                throw new TimeoutException("HID read returned no bytes.");
            }

            return buffer.Take(read).ToArray();
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("No F1 21 response within " + _settings.HidReadTimeoutMs + " ms.");
        }
    }

    private static HeadsetStatus Classify(byte[] response)
    {
        if (response.Length > 1 && response[0] == 0x02 && response.Skip(1).All(value => value == 0x00))
        {
            return new HeadsetStatus(HeadsetState.Off, "Inactive zeroed report.", response);
        }

        if (response.Length >= 3 && response[0] == 0x02 && response[1] == 0xF1 && response[2] == 0x21)
        {
            var presenceIndex = response.Length > 20 ? 19 : -1;
            if (presenceIndex >= 0 && response[presenceIndex] == 0x00)
            {
                return new HeadsetStatus(HeadsetState.Off, "F1 21 response reports headset disconnected.", response);
            }

            return new HeadsetStatus(HeadsetState.On, "Active F1 21 status response.", response);
        }

        return new HeadsetStatus(HeadsetState.Unknown, "Unexpected HID response: " + ToHex(response), response);
    }

    private static string FormatHex(ushort? value) => value.HasValue ? "0x" + value.Value.ToString("X4") : "(none)";

    private static string ToHex(byte[] bytes) => string.Join(" ", bytes.Select(value => value.ToString("X2")));

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern SafeFileHandle CreateFile(string fileName, uint desiredAccess, uint shareMode, IntPtr securityAttributes, uint creationDisposition, uint flagsAndAttributes, IntPtr templateFile);
}
