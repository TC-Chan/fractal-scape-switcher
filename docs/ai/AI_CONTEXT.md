# AI Context

## Latest Handoff Layout

User objected to scattered review builds and the hidden ZIP handoff. Root `FractalAudioSwitcher-Setup.exe` is now the intended entry point: a self-extracting .NET Framework setup bootstrap embedding the self-contained app ZIP, using the existing tested per-user installer. Exit old tray copies before installing. Build script creates that root setup and puts developer output under ignored `artifacts/`.

Earlier `publish/`, root `bin/`, and root `obj/` build/test clutter was archived under `artifacts/archive/development-builds-20261026/`, preserving settings backups and logs. An in-use old startup-review directory could not be fully moved; leave it alone until its process exits. Do not repeatedly generate new user-facing review directories. Current entry instructions supersede older ZIP/review paths below.

## Latest State: Version 1.1.0 Install Package

User approved reducing polling frequency from 250 ms to 500 ms, creating a permanent installation with Windows sign-in startup, and pushing the completed changes to GitHub. Defaults are now polling/debounce/read timeout 500 ms each.

Package: `publish/FractalAudioSwitcher-1.1.0/FractalAudioSwitcher-Windows-x64.zip`, self-contained Windows x64 runtime. `Install.cmd` installs under `%LOCALAPPDATA%\Programs\FractalAudioSwitcher`, backs up existing settings, sets polling to 500 ms, preserves output preferences, adds a shortcut/startup/uninstall registration, and launches the app. The user will run installation; packaging did not change live startup or install files. Earlier live config remains 250 ms until installer applies the new setting or the user edits it.

App version is 1.1.0. `packaging/` contains reproducible build/install/uninstall/test scripts. Build auditing is enabled by default; local offline builds may explicitly use `-SkipOnlineAudit`. Generated binaries/ZIPs remain ignored by Git.

Validation: 34 regression checks passed. Final ZIP extracted; fresh/repeated isolated installations passed using Windows PowerShell 5.1, including settings backups/preservation, 500 ms application, runtime/assets, and guarded executable startup. Real sign-in startup, uninstall UI, physical switching, CPU use, and native notification timing remain unverified.

This section supersedes older build paths and speed settings below.

This file is the fastest onboarding path for future AI sessions.

## Project

Fractal Audio Switcher is a Windows utility that automatically switches default audio output based on Fractal Design Scape headset state.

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
- The removed reference `Program.cs` observed Core Audio events only. Production code enumerates and switches render endpoints; it does not currently subscribe to endpoint-change callbacks.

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

See `docs/build-and-publish.md`. Its reconstructed publish command was subsequently run successfully for the maintenance review build; hardware confirmation remains pending.

- Config path: `%APPDATA%\FractalAudioSwitcher\config.json`.
- Log path: `%LOCALAPPDATA%\FractalAudioSwitcher\logs`.
- One-shot verification command: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --diagnose`.
- Print default render endpoints: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch-current-defaults`.
- Direct switch diagnostic: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch Fractal`.
- Normal app command: `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj`.
- Published app path: `publish\FractalAudioSwitcher\FractalAudioSwitcher.exe`.
- Active switching defaults to enabled (`DryRun = false`) per user approval on 2026-05-16.
- User confirmed on 2026-05-16 that the core functionality is working perfectly. Treat UX polish as the next phase.

## 2026-10-26 Source Review Findings

These are source-review findings, not newly reproduced hardware failures. No runtime changes were made during this review.

- Requirements above describe desired behavior. Current code also classifies read timeouts as Off and uses response index 19 for disconnection; confirm hardware behavior before changing either.
- Defaults: 1500 ms delay between completed polls, 500 ms read timeout, 500 ms debounce. Transitions require two matching observations, so debounce alone is not total switching latency.
- Initial review found restore capture happened once and initial Off capture did not exclude the headset. The subsequently authorized refresh change below addresses both.
- Failed switches are not retried while the debounced state remains unchanged, despite the earlier session note describing retry support.
- Initial review found no duplicate-instance guard, per-poll routine logging, and an unreleased native handle in the light-theme icon path. The subsequent authorized maintenance changes address these three items; settings recovery and log rotation remain unchanged. Preserve raw logs.

## 2026-10-26 Maintenance Implementation

- Normal tray startup now holds a user/session-scoped named mutex; duplicate launches exit before settings/logging/polling initialization. Diagnostic command dispatch remains before the guard.
- PNG-based tray icons are cloned into owned icons and their temporary native handles are destroyed in a finally block. Existing artwork and theme rules are unchanged.
- Routine state messages log on first observation or state/reason changes. HID selection messages log on first selection or device metadata/path changes; device absence resets that tracking. Warning/error logging is unchanged.
- Release build passed with zero warnings/errors before publishing. Published a separate review build at `publish/FractalAudioSwitcher-review/`, preserving the previous published build. Publishing succeeded with NU1900 because online vulnerability metadata was unavailable.
- Isolated checks passed for duplicate launches (including copied and published executables), lock availability after release/holder termination, 1000 icon create/use/dispose cycles without GUI resource growth, and logging change/reconnection boundaries. The harness is local under ignored `publish/verification-20261026/`.
- Actual headset switching, tray theme changes, normal UI exit, and login startup still require user confirmation. No active audio switching diagnostics were run. Do not proceed to higher-risk behavior changes until this stage is confirmed.

## 2026-10-26 Restore Preference Refresh

- User deferred physical maintenance testing and reported failure to restore speakers. Saved Beosound Explore endpoint ID differed from the active Beosound endpoint in October 24/26 logs; logs showed headset switching succeeded and restore target was unavailable.
- After discussing the mechanism, user explicitly authorized refreshing the current output information before switching to Fractal. `CaptureRestoreEndpointBeforeSwitch` now refreshes saved ID and name even if a restore target already exists.
- Capture accepts only an active non-headset output; resolved/configured headset IDs and the existing headset name hint prevent remembering Fractal. Missing defaults preserve the previous target. Unchanged preferences avoid redundant writes. Initial Off capture uses the same guard.
- No Stable ID lookup, name-based recovery, endpoint callbacks, automatic retries, timeout/timing changes, or live settings repair were added. The stale live entry is replaced when a non-Fractal Windows output is captured before the next headset switch.
- Added 18 hardware-independent regression checks in `tests/FractalAudioSwitcher.RegressionTests`, including persisted reload, replacing stale IDs, subsequent speaker choices, absent/inactive defaults, and headset exclusion.
- Published `publish/FractalAudioSwitcher-restore-review/FractalAudioSwitcher.exe`; older outputs preserved. Source build and publish succeeded. Live headset validation remains deferred by the user.

## 2026-10-26 Startup Restore Correction

- User reported an immediate restore-unavailable notification. Latest log confirmed Beosound was already active and default, but first Off processing still looked up the stale saved ID before an On cycle refreshed it.
- User clarified that normal PC startup almost always uses an external non-Fractal speaker. Coordinator now refreshes the remembered active non-Fractal default once at startup before processing any headset state. The startup capture method no longer refuses to refresh an existing preference. Fractal/missing defaults still preserve the remembered speaker.
- Startup capture exceptions are logged without terminating the polling loop. No detection, timeout, retry, or switching timing changes were made.
- Build passed with zero warnings/errors; all 22 preference checks passed, including four additional startup-capture checks. These check preference capture/persistence, not physical UI/audio behavior.
- Latest executable: `publish/FractalAudioSwitcher-startup-review/FractalAudioSwitcher.exe`. Earlier published outputs remain intact. Exit older running copies before launching it. Physical validation is still pending.

## 2026-10-26 Faster Polling And Notification Request

- User requested 1.5-second notifications and faster switching after observing delays in both directions.
- Default polling delay reduced from 1500 to 250 ms. Debounce and HID read timeout remain 500 ms, with the same classification and sequential polling. On transitions should be detected sooner; no hardware latency measurement has been performed. Timeout-based Off responses still add read latency.
- Existing live settings were backed up to `publish/settings-backups/config-before-speed-042a5e58aa0a451b9e594d9dc40095df.json`; only PollIntervalMs changed from 1500 to 250. Restart required for the running app to load it. Other configured values were preserved.
- Notification call now requests 1500 ms. Microsoft documents that modern Windows ignores this duration in favor of system accessibility settings: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.notifyicon.showballoontip . This does not enforce 1.5-second dismissal. No custom popup or Windows-wide setting change was introduced.
- All 34 preference/timing checks passed, including 12 additional checks for polling defaults, sustained On/Off debounce, one-poll blips, unchanged state, and Unknown. Published successfully to `publish/FractalAudioSwitcher-speed-review/`. Physical timing/UI validation remains pending.
