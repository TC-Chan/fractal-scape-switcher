# Next Steps

Current user-facing entry point: root `FractalAudioSwitcher-Setup.exe`. Exit the running tray copy, then double-click Setup. New developer outputs belong under `artifacts/`, not at root or in `publish/`. Earlier ZIP handoff paths below are historical; old build/test output is preserved in `artifacts/archive/development-builds-20261026/`. The remaining old startup-review directory is in use and should only be cleaned after that process exits.

## Current Priority: Install Version 1.1.0

User approved 500 ms polling, a permanent per-user install package with sign-in startup, and pushing source changes to GitHub. Source default is now 500 ms, with 500 ms debounce/read timeout. Package installer updates existing settings to 500 ms after backing them up.

Ready package: `publish/FractalAudioSwitcher-1.1.0/FractalAudioSwitcher-Windows-x64.zip`. Extract, exit existing tray copies, and run `Install.cmd`. Includes .NET runtime, Start menu shortcut, per-user startup registration, and uninstall entry. User requested to perform installation themselves; no live installation/startup changes were made during packaging.

34 regression checks passed. Final ZIP was extracted and tested with Windows PowerShell 5.1 for fresh install, reinstall, settings preservation/backups, and bundled app runtime startup under the instance guard. Sign-in startup, physical headset behavior, actual notification duration, and Windows Settings uninstall still require installed-app verification.

Higher-risk follow-ups remain: timeout classification, retry recovery, settings error recovery, log rotation, and avoiding repeated HID enumeration if profiling justifies it. Do not delete raw logs. Native notification duration remains Windows-controlled.

The entries below retain the earlier review sequence; this section supersedes older executable paths and timing recommendations.

## Initial Build Status

Initial build is complete.

Validated capabilities:

- Windows tray app with no main window.
- Fractal Scape on/off detection.
- Automatic Windows render output switching.
- Native text-only notifications.
- Theme-aware tray icon assets.
- `Start with Windows` tray toggle.
- Published executable under `publish/FractalAudioSwitcher/`.

## Core Logic Caution

Core functionality is user-validated. Do not change the main headset detection or audio switching logic unless a confirmed regression appears.

## Current Post-Build Next Steps

Core functionality is user-validated. Do not change the main headset detection or audio switching logic unless a confirmed regression appears.

As of 2026-10-26, the user selected a staged maintenance approach:

1. Refresh documentation and record build/publish instructions: completed. The reconstructed publish command subsequently succeeded for the separate review build.
2. Duplicate-instance protection, tray icon handle cleanup, and reduced repetitive logging: authorized and implemented. Builds and isolated checks passed. Review executable: `publish/FractalAudioSwitcher-review/FractalAudioSwitcher.exe`. Confirm real headset switching, tray appearance/theme changes, normal Exit/relaunch, and startup before advancing.
3. User deferred physical testing and authorized refreshing the remembered non-Fractal output before each headset switch. Implemented with 18 passing isolated regression checks; current review executable is `publish/FractalAudioSwitcher-restore-review/FractalAudioSwitcher.exe`.
4. Confirm capture/restore on hardware when the user is ready: exit old copies, launch the new review app with headset Off, select the intended speaker in Windows, then perform an On/Off cycle. Also revisit deferred maintenance checks. Timeout classification, switching latency, settings recovery, log rotation, and packaging strategy remain for later discussion.

Startup follow-up: an initial false restore failure was confirmed while Beosound was already the default. Startup now refreshes the active non-Fractal default before first headset-state processing. Build and 22 preference checks passed. Current executable is `publish/FractalAudioSwitcher-startup-review/FractalAudioSwitcher.exe`; start with the intended speaker selected and confirm no false startup warning, then check an On/Off cycle when ready.

Only the agreed restore-capture behavior has changed in this stage. See `AI_CONTEXT.md` for implementation and test limits, and `../build-and-publish.md` for verification guidance. Preserve raw logs.

Latest update: user authorized faster switching and requested 1.5-second notifications. Current executable is `publish/FractalAudioSwitcher-speed-review/FractalAudioSwitcher.exe`. Polling delay is 250 ms (including the owner's backed-up live settings), with debounce/read timeout still 500 ms. All 34 regression checks passed. Restart to apply settings and assess physical latency. Native notification call requests 1500 ms but Windows controls actual duration; exact dismissal would require a separately agreed notification implementation. Earlier physical checks remain pending.
