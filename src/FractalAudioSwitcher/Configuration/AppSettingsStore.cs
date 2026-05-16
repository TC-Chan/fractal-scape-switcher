using System.Text.Json;

namespace FractalAudioSwitcher.Configuration;

internal sealed class AppSettingsStore
{
    private readonly string _path;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public AppSettingsStore(string path)
    {
        _path = path;
    }

    public string Path => _path;

    public AppSettings Load()
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_path)!);
        if (!File.Exists(_path))
        {
            var created = new AppSettings();
            Save(created);
            return created;
        }

        var json = File.ReadAllText(_path);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, JsonSerializer.Serialize(settings, _jsonOptions));
    }

    public static AppSettingsStore CreateDefault()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var path = System.IO.Path.Combine(appData, "FractalAudioSwitcher", "config.json");
        return new AppSettingsStore(path);
    }
}
