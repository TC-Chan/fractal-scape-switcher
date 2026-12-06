# Build and Publish

## Current User Handoff

Double-click `FractalAudioSwitcher-Setup.exe` at the repository root after exiting existing tray copies. The setup embeds and extracts the package automatically. Developer builds and ZIPs now go under ignored `artifacts/`; older review builds and verification folders were archived under `artifacts/archive/development-builds-20261026/`. Any remaining `publish/FractalAudioSwitcher-startup-review` folder is locked by an old running process and can be removed once that copy exits; do not use it to launch the app.

## Installable Package (Version 1.1.0)

The current install package bundles .NET and sets polling to 500 ms. Build it with `packaging/Build-Package.ps1`; see `packaging/README.md` for installation, uninstall, and isolated verification. Ready ZIP: `publish/FractalAudioSwitcher-1.1.0/FractalAudioSwitcher-Windows-x64.zip`.

Extract the full ZIP, exit running copies, then run `Install.cmd`. It registers startup for the current user's next sign-in and launches from the stable install folder. The user performs installation; no reboot/login test has been carried out. The developer commands below also support framework-dependent review builds.

## Prerequisites

Use Windows and a .NET SDK capable of building `net8.0-windows`. Project-file commands avoid requiring `.slnx` support in older SDKs. Existing release artifacts target Windows x64 and reference the .NET 8 Windows Desktop runtime.

Run commands from the repository root in PowerShell.

## Build

```powershell
dotnet build .\src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -c Release
```

## Publish to the existing location

The original publish invocation was not retained. The command below is reconstructed from existing output: a Windows x64 executable containing the app assemblies, external icon assets, and no bundled .NET runtime. It has not been rerun or release-validated during the 2026-10-26 documentation review. The precise historical publish flags remain unconfirmed.

Exit any running copy before publishing into its directory.

```powershell
dotnet publish .\src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o .\publish\FractalAudioSwitcher
```

Expected output includes `FractalAudioSwitcher.exe` and `Assets`. A `.pdb` may also be produced. Keep assets alongside the executable. The matching .NET 8 Windows Desktop runtime is required on the destination computer. This does not create an installer. Packaging changes are a separate task.

Subsequent verification on 2026-10-26: this command succeeded with the output directory changed to `publish/FractalAudioSwitcher-review`, preserving the existing published app. The output included the executable, PDB, and four icon assets. The published executable passed the duplicate-launch exit check. NuGet reported NU1900 because online vulnerability metadata was unavailable. This verifies publishing and guarded startup, not normal tray operation or hardware switching.

## Verification after implementation changes

1. Build and inspect warnings/errors before publishing.
2. Start the published app; confirm tray presence, status, and clean exit.
3. Check black/white icon visibility and theme-change refresh.
4. With the actual headset, confirm on/off switching, named success notifications, and preservation of Communications and microphone defaults.
5. Inspect the new log for errors. Preserve existing raw logs.
6. If startup behavior changed, check the registered executable path and verify login startup separately.

A successful build does not verify hardware behavior. Initial hardware validation is recorded in `ai/SESSION_LOG.md`.

## Diagnostic commands

Hardware-independent restore-preference regression checks (use isolated test settings under the test output folder):

```powershell
dotnet run --project .\tests\FractalAudioSwitcher.RegressionTests\FractalAudioSwitcher.RegressionTests.csproj -c Release
```

The tests compile the production audio/configuration/logging source directly and exercise the preference-saving method without creating Core Audio controllers or communicating with hardware. They do not verify physical switching.

The latest review build is in `publish/FractalAudioSwitcher-speed-review/`, including startup correction and 250 ms polling. Publish succeeded using the command above with that output directory. For this local verification, NuGet's online audit was disabled via a command-line property because its metadata service was unavailable; no audit setting was added to project files. All 34 preference/timing checks pass; actual startup tray/audio behavior and switching latency still require physical confirmation.

Print default endpoints without requesting an audio switch:

```powershell
dotnet run --project .\src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch-current-defaults
```

Poll the dongle once with the existing status request:

```powershell
dotnet run --project .\src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --diagnose
```

The following actively changes output to the first active endpoint matching the supplied name. Use during intentional switching tests:

```powershell
dotnet run --project .\src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch Fractal
```

Diagnostics load settings and create logs; the HID diagnostic communicates with the dongle. This is a Windows GUI executable, so console output visibility depends on its launch method; inspect logs if console output is absent.
