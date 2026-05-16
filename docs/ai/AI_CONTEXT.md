# AI Context

This file is the fastest onboarding path for future AI sessions.

## Project

Fractal Audio Switcher is intended to become a Windows utility that automatically switches default audio output based on Fractal Design Scape headset state.

Current phase: initial build complete. The tray app detects headset state and switches audio successfully; future work should be UX polish, packaging, or confirmed bug fixes.

## Current Workspace

Important files:

- `docs/` - project requirements, AI context, research notes, and templates.
- `src/FractalAudioSwitcher/` - production `.NET 8` Windows Forms tray app.
- `FractalAudioSwitcher.slnx` - solution file for the production app.
- `publish/FractalAudioSwitcher/` - easy-run published executable output.

The production app is implemented and user-validated. It uses a no-main-window tray `ApplicationContext`, local JSON config, local logs, HID polling, Core Audio endpoint discovery/switching, native text-only balloon notifications, theme-aware tray icons, and a per-user `Start with Windows` toggle.

The old raw `reference/` folder was removed after confirming the production source and solution do not depend on it. Historical findings remain summarized in `docs/research/` and `docs/ai/SESSION_LOG.md`.

## What We Know

- Fractal Scape dongle was observed as VID `0x36BC`, PID `0x0001`.
- Product name: `Fractal Scape Dongle`.
- Manufacturer: `Fractal`.
- Four relevant HID interfaces were observed.
- The strongest status candidate is usage page `0xFF00`, usage `0x0001`, input/output `64` bytes.
- Active polling logs show successful 64-byte writes and reads using report ID `0x02` with request bytes beginning `02 F1 21`.
- Responses include repeated payloads beginning `02 F1 21 ...`.
- Option C testing validated the `F1 21`-style status request for this project.
- The reference `Program.cs` observes Core Audio render-device events but does not switch devices.

## Current Direction

Current build direction:

1. Do not change the main headset detection or Core Audio switching logic unless fixing a confirmed regression.
2. Focus future work on user experience polish, packaging, startup behavior, installer/distribution, and small ergonomics.
3. Keep diagnostic commands available, but avoid using them as a reason to refactor working core logic.

## Product Decisions

- The app must run as an executable with no main UI.
- The app should live in the Windows taskbar/system tray area only.
- The app should communicate headset status as headphone on/off.
- Headphone on means the app can read an active expected Fractal headset status.
- Headphone off means only USB/HID gone or inactive zeroed status report such as `02 00 00 00 ...`.
- Any other status-read failure should be unknown/error, not off.
- When headphone is on, switch Windows audio output to the Fractal Scape headphone.
- When headphone is off, switch Windows audio output to the specific non-headphone output device selected by the user in Windows audio output settings.
- Send a notification whenever an audio switch happens.
- Success notification format should clearly label the target device, for example `Audio Device Switched to: Fractal Scape`.
- If restoring the original/default non-headphone output fails because the device is gone, warn the user and keep Fractal Scape as the output.
- Do not show a confirmation window before switching.
- Proposed debounce is `500 ms`, adjustable up to `1000 ms` if testing shows false switches.
- The first version's tray menu needs read-only status, such as `Device: On` or `Device: Off`, plus Exit.
- Use only the Fractal Design geometric mark as the tray icon, not the text/wordmark.
- Tray icon must be theme-aware: black mark in Windows Light Mode, white mark in Windows Dark Mode.
- Use whichever notification mechanism is easiest and reliable first.
- Do not switch microphone, capture, or communications devices.
- Recommended audio roles: switch Console and Multimedia render defaults, leave Communications unchanged.
- Recommended restore target handling: capture and persist the current non-headphone endpoint ID before the first switch to Fractal Scape; use config only if automatic detection fails.

## Collaboration Rules For AI

- Read `docs/README.md` and this file before changing code.
- Check `docs/ai/DECISIONS.md` before choosing architecture.
- Update documentation when making decisions or discovering protocol facts.
- Do not delete raw logs.
- Keep protocol assumptions marked as assumptions until validated.
- Do not send new HID command payloads in normal app code without documenting them. The `F1 21`-style status request is validated by Option C testing but response classification still needs careful implementation.
- Prefer small, reversible implementation steps.
- The main on/off detection and output-switching path is now user-validated. Do not redesign or substantially refactor it during UX polish work.

## Current Build Notes

- Config path: `%APPDATA%\FractalAudioSwitcher\config.json`.
- Log path: `%LOCALAPPDATA%\FractalAudioSwitcher\logs`.
- One-shot verification command: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --diagnose`.
- Print default render endpoints: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch-current-defaults`.
- Direct switch diagnostic: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch Fractal`.
- Normal app command: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj`.
- Published app path: `publish\FractalAudioSwitcher\FractalAudioSwitcher.exe`.
- Active switching defaults to enabled (`DryRun = false`) per user approval on 2026-05-16.
- User confirmed on 2026-05-16 that the core functionality is working perfectly. Treat UX polish as the next phase.
