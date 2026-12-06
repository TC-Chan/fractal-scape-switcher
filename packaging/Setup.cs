using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;

internal static class Setup
{
    [STAThread]
    private static int Main(string[] args)
    {
        bool extractOnly = args.Length == 2 && args[0] == "--extract-only";
        string workingDirectory = null;
        try
        {
            if (args.Length != 0 && !extractOnly)
                throw new InvalidOperationException("Start this installer by double-clicking it.");

            workingDirectory = extractOnly
                ? Path.GetFullPath(args[1])
                : Path.Combine(Path.GetTempPath(), "FractalAudioSwitcher-Setup-" + Guid.NewGuid().ToString("N"));
            if (Directory.Exists(workingDirectory))
                throw new InvalidOperationException("The extraction folder already exists. Choose a new folder.");
            Directory.CreateDirectory(workingDirectory);
            string archive = Path.Combine(workingDirectory, "package.zip");
            using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("Package.zip"))
            using (FileStream output = File.Create(archive))
            {
                if (resource == null) throw new InvalidOperationException("Installer payload is missing.");
                resource.CopyTo(output);
            }
            ZipFile.ExtractToDirectory(archive, workingDirectory);
            if (extractOnly) return 0;

            string script = Path.Combine(workingDirectory, "FractalAudioSwitcher-Windows-x64", "Install.ps1");
            var start = new ProcessStartInfo
            {
                FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"WindowsPowerShell\v1.0\powershell.exe"),
                Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = workingDirectory
            };
            using (Process process = Process.Start(start))
            {
                var output = process.StandardOutput.ReadToEndAsync();
                var error = process.StandardError.ReadToEndAsync();
                process.WaitForExit();
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("Installation failed. Exit any running Fractal Audio Switcher and try again.\n\n" + error.Result);
            }
            MessageBox.Show("Fractal Audio Switcher is installed and running.\n\nIt will start automatically when you sign in to Windows.\nPolling is set to 500 ms.", "Fractal Audio Switcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }
        catch (Exception error)
        {
            if (!extractOnly)
                MessageBox.Show(error.Message, "Fractal Audio Switcher Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 1;
        }
        finally
        {
            if (!extractOnly && workingDirectory != null)
            {
                string fullPath = Path.GetFullPath(workingDirectory);
                string prefix = Path.Combine(Path.GetTempPath(), "FractalAudioSwitcher-Setup-");
                if (fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    try { Directory.Delete(fullPath, true); }
                    catch { /* Temporary installer files can be removed by Windows later. */ }
                }
            }
        }
    }
}
