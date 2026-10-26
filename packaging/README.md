# Windows install package

The user-facing installer is `FractalAudioSwitcher-Setup.exe` at the repository root. Exit the running tray app and double-click it. It embeds the ZIP described below and runs the per-user installer; no manual extraction or script launch is required. The bootstrap uses Windows' built-in .NET Framework, while the app includes its own .NET runtime.

The ZIP installs version 1.1.0 for the current Windows account. It includes the Windows x64 .NET runtime, app binaries and assets, `Install.cmd`, `Install.ps1`, and `Uninstall.ps1`. No administrator rights or separate runtime download are needed.

Extract the entire ZIP, exit any running tray copy, and run `Install.cmd`. Installation uses `%LOCALAPPDATA%\Programs\FractalAudioSwitcher`, adds a Start menu shortcut, enables the existing per-user Run-key startup mechanism, registers the app in Windows Installed apps, and launches it. Actual auto-launch occurs when this user signs in, not before login. Windows Startup Apps settings can override startup registration.

The installer backs up existing settings alongside `config.json`, sets polling to 500 ms, and preserves other settings. Uninstall requires closing the tray app and retains settings, backups, and logs. Existing review/source copies are not deleted. The installer refuses to continue while a process named FractalAudioSwitcher is running so it cannot leave a competing old tray copy active.

## Build and check

From the repository root:

```powershell
.\packaging\Build-Package.ps1
```

This creates `FractalAudioSwitcher-Setup.exe` at the root plus developer output under ignored `artifacts/`. ZIP and checksum files remain in that build directory. To select a developer build destination, pass `-OutputDirectory` with a new directory name. `-SkipOnlineAudit` is available for offline local builds; auditing remains enabled by default. The root setup executable is generated and ignored by Git. The setup bootstrap is compiled using the built-in Windows .NET Framework compiler.

Extract the ZIP, then run:

```powershell
.\packaging\Test-Package.ps1 -PackageDirectory 'path\to\extracted\FractalAudioSwitcher-Windows-x64'
```

This verifies fresh/repeated isolated installs and settings preservation using Windows PowerShell 5.1, then checks packaged runtime startup under an already-held instance lock. It does not alter live startup entries/shortcuts or exercise physical headset switching. Run the regression checks described in `docs/build-and-publish.md` as well.

The setup executable supports `--extract-only <new-folder>` for verifying its embedded payload without installation. Test folders belong under `artifacts/`. Actual sign-in startup and uninstall through Windows Settings still require an installed-app check. Generated setup/ZIP files are unsigned and are not committed to Git; package scripts and app source are committed. No GitHub Release is created by the build script.
