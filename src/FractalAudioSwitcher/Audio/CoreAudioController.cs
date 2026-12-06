using FractalAudioSwitcher.Configuration;
using FractalAudioSwitcher.Logging;
using System.Runtime.InteropServices;

namespace FractalAudioSwitcher.Audio;

internal sealed class CoreAudioController : IDisposable
{
    private static readonly PROPERTYKEY PkeyDeviceFriendlyName = new(new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 14);
    private readonly IMMDeviceEnumerator _enumerator;
    private readonly AppSettings _settings;
    private readonly AppSettingsStore _settingsStore;
    private readonly AppLogger _logger;

    public CoreAudioController(AppSettings settings, AppSettingsStore settingsStore, AppLogger logger)
    {
        _settings = settings;
        _settingsStore = settingsStore;
        _logger = logger;
        _enumerator = ComFactory.CreateInstance<IMMDeviceEnumerator>(ComIds.MMDeviceEnumerator);
    }

    public IReadOnlyList<AudioEndpoint> EnumerateRenderEndpoints()
    {
        var consoleDefault = GetDefaultEndpointId(ERole.eConsole);
        var multimediaDefault = GetDefaultEndpointId(ERole.eMultimedia);
        var endpoints = new List<AudioEndpoint>();

        Marshal.ThrowExceptionForHR(_enumerator.EnumAudioEndpoints(EDataFlow.eRender, DeviceState.All, out var collection));
        try
        {
            Marshal.ThrowExceptionForHR(collection.GetCount(out var count));
            for (uint index = 0; index < count; index++)
            {
                Marshal.ThrowExceptionForHR(collection.Item(index, out var device));
                try
                {
                    var endpoint = Snapshot(device, consoleDefault, multimediaDefault);
                    endpoints.Add(endpoint);
                }
                finally
                {
                    ReleaseIfComObject(device);
                }
            }
        }
        finally
        {
            ReleaseIfComObject(collection);
        }

        return endpoints;
    }

    public AudioEndpoint? GetDefaultRenderEndpoint(ERole role)
    {
        var id = GetDefaultEndpointId(role);
        return id is null ? null : EnumerateRenderEndpoints().FirstOrDefault(endpoint => endpoint.Id == id);
    }

    public AudioEndpoint? FindHeadsetEndpoint()
    {
        var endpoints = EnumerateRenderEndpoints();
        if (!string.IsNullOrWhiteSpace(_settings.HeadsetEndpointId))
        {
            var configured = endpoints.FirstOrDefault(endpoint => endpoint.Id == _settings.HeadsetEndpointId);
            if (configured is not null)
            {
                return configured;
            }
        }

        return endpoints
            .Where(endpoint => endpoint.State == DeviceState.Active)
            .FirstOrDefault(endpoint => endpoint.FriendlyName.Contains(_settings.HeadsetEndpointNameHint, StringComparison.OrdinalIgnoreCase));
    }

    public AudioEndpoint? GetRestoreEndpoint()
    {
        var endpoints = EnumerateRenderEndpoints();
        if (!string.IsNullOrWhiteSpace(_settings.RestoreEndpointId))
        {
            return endpoints.FirstOrDefault(endpoint => endpoint.Id == _settings.RestoreEndpointId);
        }

        if (!string.IsNullOrWhiteSpace(_settings.RestoreEndpointNameHint))
        {
            return endpoints.FirstOrDefault(endpoint =>
                endpoint.State == DeviceState.Active &&
                endpoint.FriendlyName.Contains(_settings.RestoreEndpointNameHint, StringComparison.OrdinalIgnoreCase));
        }

        return null;
    }

    public bool HasRestoreEndpointConfigured()
    {
        return !string.IsNullOrWhiteSpace(_settings.RestoreEndpointId) ||
            !string.IsNullOrWhiteSpace(_settings.RestoreEndpointNameHint);
    }

    public void CaptureCurrentDefaultAsRestoreEndpoint()
    {
        var current = GetDefaultRenderEndpoint(ERole.eMultimedia) ?? GetDefaultRenderEndpoint(ERole.eConsole);
        if (TryRememberRestoreEndpoint(current, null, _settings, _settingsStore))
        {
            _logger.Info("Captured current default as restore endpoint: " + current!.FriendlyName + " | " + current.Id);
        }
    }

    public void CaptureRestoreEndpointBeforeSwitch(AudioEndpoint headset)
    {
        var current = GetDefaultRenderEndpoint(ERole.eMultimedia) ?? GetDefaultRenderEndpoint(ERole.eConsole);
        if (TryRememberRestoreEndpoint(current, headset, _settings, _settingsStore))
        {
            _logger.Info("Refreshed restore endpoint before headset switch: " + current!.FriendlyName + " | " + current.Id);
        }
    }

    internal static bool TryRememberRestoreEndpoint(
        AudioEndpoint? current,
        AudioEndpoint? headset,
        AppSettings settings,
        AppSettingsStore settingsStore)
    {
        // Never replace the speaker preference with the headset or an unavailable output.
        if (current is null || current.State != DeviceState.Active ||
            current.Id == headset?.Id || current.Id == settings.HeadsetEndpointId ||
            (!string.IsNullOrWhiteSpace(settings.HeadsetEndpointNameHint) &&
             current.FriendlyName.Contains(settings.HeadsetEndpointNameHint, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        if (settings.RestoreEndpointId == current.Id && settings.RestoreEndpointNameHint == current.FriendlyName)
        {
            return false;
        }

        settings.RestoreEndpointId = current.Id;
        settings.RestoreEndpointNameHint = current.FriendlyName;
        settingsStore.Save(settings);
        return true;
    }

    public bool IsDefault(AudioEndpoint endpoint)
    {
        return endpoint.IsConsoleDefault && endpoint.IsMultimediaDefault;
    }

    public AudioSwitchResult SetDefaultRenderEndpoint(AudioEndpoint endpoint)
    {
        if (endpoint.State != DeviceState.Active)
        {
            throw new InvalidOperationException("Endpoint is not active: " + endpoint.FriendlyName);
        }

        var policyConfig = ComFactory.CreateInstance<IPolicyConfig>(ComIds.PolicyConfigClient);
        var consoleResult = 0;
        var multimediaResult = 0;
        try
        {
            consoleResult = policyConfig.SetDefaultEndpoint(endpoint.Id, ERole.eConsole);
            multimediaResult = policyConfig.SetDefaultEndpoint(endpoint.Id, ERole.eMultimedia);
        }
        finally
        {
            ReleaseIfComObject(policyConfig);
        }

        var consoleVerified = GetDefaultEndpointId(ERole.eConsole) == endpoint.Id;
        var multimediaVerified = GetDefaultEndpointId(ERole.eMultimedia) == endpoint.Id;
        var success = consoleResult >= 0 &&
            multimediaResult >= 0 &&
            consoleVerified &&
            multimediaVerified;

        _logger.Info("SetDefaultEndpoint target=" + endpoint.FriendlyName +
            " consoleHr=0x" + consoleResult.ToString("X8") +
            " multimediaHr=0x" + multimediaResult.ToString("X8") +
            " consoleVerified=" + consoleVerified +
            " multimediaVerified=" + multimediaVerified);

        return new AudioSwitchResult(success, endpoint, consoleResult, multimediaResult, consoleVerified, multimediaVerified);
    }

    private string? GetDefaultEndpointId(ERole role)
    {
        var result = _enumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, role, out var device);
        if (result < 0 || device is null)
        {
            return null;
        }

        try
        {
            Marshal.ThrowExceptionForHR(device.GetId(out var id));
            return id;
        }
        finally
        {
            ReleaseIfComObject(device);
        }
    }

    private static AudioEndpoint Snapshot(IMMDevice device, string? consoleDefault, string? multimediaDefault)
    {
        Marshal.ThrowExceptionForHR(device.GetId(out var id));
        Marshal.ThrowExceptionForHR(device.GetState(out var state));
        var name = GetFriendlyName(device);
        return new AudioEndpoint(id, name, state, id == consoleDefault, id == multimediaDefault);
    }

    private static string GetFriendlyName(IMMDevice device)
    {
        var result = device.OpenPropertyStore(StorageAccess.Read, out var propertyStore);
        if (result < 0 || propertyStore is null)
        {
            return "<unavailable>";
        }

        try
        {
            var key = PkeyDeviceFriendlyName;
            result = propertyStore.GetValue(ref key, out var value);
            if (result < 0)
            {
                return "<unavailable>";
            }

            try
            {
                return value.GetString() ?? "<unnamed>";
            }
            finally
            {
                PropVariantClear(ref value);
            }
        }
        finally
        {
            ReleaseIfComObject(propertyStore);
        }
    }

    public void Dispose()
    {
        ReleaseIfComObject(_enumerator);
    }

    private static void ReleaseIfComObject(object? value)
    {
        if (value is not null && Marshal.IsComObject(value))
        {
            Marshal.ReleaseComObject(value);
        }
    }

    [DllImport("ole32.dll")]
    private static extern int PropVariantClear(ref PROPVARIANT pvar);
}

internal static class ComIds
{
    public static readonly Guid MMDeviceEnumerator = new("BCDE0395-E52F-467C-8E3D-C4579291692E");
    public static readonly Guid PolicyConfigClient = new("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9");
}

internal static class ComFactory
{
    public static T CreateInstance<T>(Guid classId)
    {
        var type = Type.GetTypeFromCLSID(classId, throwOnError: true)
            ?? throw new InvalidOperationException("COM class was not found: " + classId);

        return (T)(Activator.CreateInstance(type)
            ?? throw new InvalidOperationException("COM class could not be created: " + classId));
    }
}

[ComImport]
[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMMDeviceEnumerator
{
    [PreserveSig]
    int EnumAudioEndpoints(EDataFlow dataFlow, DeviceState stateMask, out IMMDeviceCollection devices);

    [PreserveSig]
    int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice endpoint);

    [PreserveSig]
    int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);

    [PreserveSig]
    int RegisterEndpointNotificationCallback(IntPtr client);

    [PreserveSig]
    int UnregisterEndpointNotificationCallback(IntPtr client);
}

[ComImport]
[Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMMDeviceCollection
{
    [PreserveSig]
    int GetCount(out uint count);

    [PreserveSig]
    int Item(uint index, out IMMDevice device);
}

[ComImport]
[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMMDevice
{
    [PreserveSig]
    int Activate(ref Guid iid, uint classContext, IntPtr activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object interfacePointer);

    [PreserveSig]
    int OpenPropertyStore(StorageAccess access, out IPropertyStore properties);

    [PreserveSig]
    int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);

    [PreserveSig]
    int GetState(out DeviceState state);
}

[ComImport]
[Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPropertyStore
{
    [PreserveSig]
    int GetCount(out uint propertyCount);

    [PreserveSig]
    int GetAt(uint propertyIndex, out PROPERTYKEY key);

    [PreserveSig]
    int GetValue(ref PROPERTYKEY key, out PROPVARIANT value);

    [PreserveSig]
    int SetValue(ref PROPERTYKEY key, ref PROPVARIANT value);

    [PreserveSig]
    int Commit();
}

[ComImport]
[Guid("F8679F50-850A-41CF-9C72-430F290290C8")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPolicyConfig
{
    [PreserveSig] int GetMixFormat();
    [PreserveSig] int GetDeviceFormat();
    [PreserveSig] int ResetDeviceFormat();
    [PreserveSig] int SetDeviceFormat();
    [PreserveSig] int GetProcessingPeriod();
    [PreserveSig] int SetProcessingPeriod();
    [PreserveSig] int GetShareMode();
    [PreserveSig] int SetShareMode();
    [PreserveSig] int GetPropertyValue();
    [PreserveSig] int SetPropertyValue();
    [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string deviceId, ERole role);
    [PreserveSig] int SetEndpointVisibility();
}

internal enum StorageAccess
{
    Read = 0
}

[StructLayout(LayoutKind.Sequential)]
internal struct PROPERTYKEY
{
    public Guid FmtId;
    public uint Pid;

    public PROPERTYKEY(Guid fmtId, uint pid)
    {
        FmtId = fmtId;
        Pid = pid;
    }
}

[StructLayout(LayoutKind.Explicit)]
internal struct PROPVARIANT
{
    [FieldOffset(0)]
    private ushort _valueType;

    [FieldOffset(8)]
    private IntPtr _value;

    public string? GetString()
    {
        return _valueType == 31 && _value != IntPtr.Zero
            ? Marshal.PtrToStringUni(_value)
            : null;
    }
}
