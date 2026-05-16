namespace FractalAudioSwitcher.Logging;

internal sealed class AppLogger : IDisposable
{
    private readonly object _gate = new();
    private readonly StreamWriter _writer;

    public AppLogger(string logDirectory)
    {
        Directory.CreateDirectory(logDirectory);
        var path = Path.Combine(logDirectory, "fractal-audio-switcher-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
        LogPath = path;
        _writer = new StreamWriter(path, false) { AutoFlush = true };
    }

    public string LogPath { get; }

    public void Info(string message) => Write("INFO", message);
    public void Warn(string message) => Write("WARN", message);
    public void Error(string message, Exception? exception = null) => Write("ERROR", exception is null ? message : message + " | " + exception);

    private void Write(string level, string message)
    {
        lock (_gate)
        {
            _writer.WriteLine("[{0:O}] {1} {2}", DateTimeOffset.Now, level, message);
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _writer.Dispose();
        }
    }
}
