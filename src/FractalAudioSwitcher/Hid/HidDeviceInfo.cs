namespace FractalAudioSwitcher.Hid;

internal sealed record HidDeviceInfo(
    string DevicePath,
    ushort? VendorId,
    ushort? ProductId,
    string? ProductName,
    string? Manufacturer,
    ushort? UsagePage,
    ushort? Usage,
    ushort? InputReportByteLength,
    ushort? OutputReportByteLength);
