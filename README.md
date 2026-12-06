# Fractal Audio Switcher

A Windows tray utility that switches normal audio output between a Fractal Design Scape headset and a saved non-headset output. It has no main window and uses local settings and logs.

## Current status

The initial build was user-validated on 2026-05-16. It uses .NET 8 Windows Forms, HID polling, and Windows Core Audio. Preserve the working detection and switching path unless addressing a confirmed issue.

## Use

**Exit any running tray copy, then double-click `FractalAudioSwitcher-Setup.exe` in this folder.** No ZIP extraction or script launch is required. It installs version 1.1.0 under `%LOCALAPPDATA%\Programs\FractalAudioSwitcher`, enables startup at sign-in, adds a Start menu shortcut and Windows uninstall entry, and launches the app. The app includes .NET, so no separate runtime installation is required. Polling is set to 500 ms, with a backup of any existing settings. See [packaging instructions](packaging/README.md).

After installation, open **Fractal Audio Switcher** from Start, or let it start automatically at sign-in. The tray menu shows device status, **Start with Windows**, and **Exit**. Active switching is enabled by default. Run the installed copy rather than old review builds.

The app switches Console and Multimedia render defaults and leaves Communications and microphone defaults alone. At startup and immediately before switching to Fractal, it refreshes the saved restore target from the currently selected active non-Fractal output. If Fractal is already selected, it preserves the last remembered speaker. Starting with your desired speaker already selected replaces an outdated saved target before the first headset state is processed.

- Settings: `%APPDATA%\FractalAudioSwitcher\config.json`
- Default logs: `%LOCALAPPDATA%\FractalAudioSwitcher\logs`

## Development and project memory

- [Build, publish, and verification](docs/build-and-publish.md)
- [Documentation index](docs/README.md)
- [Current implementation and review findings](docs/ai/AI_CONTEXT.md)
- [Remaining questions](docs/app-requirements/open-questions.md)
- [Installer source, build, and package verification](packaging/README.md)

`src/`, `tests/`, `docs/`, and `packaging/` contain maintained project files. `artifacts/` contains ignored developer build output, archived review builds, and verification files; it is not the installation location. The root setup executable is generated and ignored by Git. A fresh source checkout requires running the package build script to create it.
