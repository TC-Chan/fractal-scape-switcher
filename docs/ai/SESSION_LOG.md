# Session Log

## 2026-10-26 - Clean Up The User Handoff

- User objected to scattered generated folders and lack of a discoverable root executable. Added `packaging/Setup.cs`, a Windows .NET Framework bootstrap embedding the self-contained ZIP and launching the existing per-user installer. Build script now generates root `FractalAudioSwitcher-Setup.exe` and keeps developer output under ignored `artifacts/`.
- Archived older generated publish/root bin/root obj outputs under `artifacts/archive/development-builds-20261026/`, retaining settings backups and raw logs. An old running startup-review process locked its directory; retained that directory rather than stopping the user's app.
- Updated root README and current handoff documentation to point to Setup instead of buried review ZIPs. Existing installation behavior, app polling, and audio logic were not changed.
- Verification: root setup executed in extract-only mode and its embedded ZIP checksum matched the built package. The extracted payload passed fresh/repeated isolated installation and runtime startup checks using Windows PowerShell 5.1. No live installation/startup settings were modified.

## 2026-10-26 - Version 1.1.0 Package And 500 ms Polling

- User approved 500 ms polling, requested an install package with reliable Windows startup, and authorized Git push.
- Changed default polling to 500 ms; retained 500 ms debounce/read timeout and requested native notification duration of 1500 ms (actual duration remains Windows-controlled).
- Added per-user install/uninstall/build/test scripts and app version 1.1.0. Installer bundles runtime/assets, uses `%LOCALAPPDATA%\Programs\FractalAudioSwitcher`, backs up settings and updates polling, preserves speaker preferences, registers sign-in startup/Start menu/uninstall, and launches. Requires closing existing tray copies instead of killing them. Uninstall validates its fixed absolute target/marker and retains user settings/logs.
- All 34 regression checks passed. Final self-contained ZIP extracted and tested through Windows PowerShell 5.1 for fresh install/reinstall, settings backup/preservation, correct 500 ms polling, installed assets/runtime, and successful guarded executable startup. No live app installation, audio switching, startup registration, or user config modification occurred during packaging. User will install.
- Final package: `publish/FractalAudioSwitcher-1.1.0/FractalAudioSwitcher-Windows-x64.zip`. SHA-256: `113ACD1697193B8487971CB961DE0A4814D610F71E43180ECC948FB8F8601BD3`.
- Runtime packages were available locally. Local build explicitly skipped unavailable online audit metadata; build script keeps auditing enabled unless `-SkipOnlineAudit` is supplied. No installer engine download was needed.
- Fetched origin/dev and confirmed it matched the local base before preparing the authorized commit/push. Generated packages/test outputs remain ignored by Git.

## 2026-10-26 - Polling Speed And Notification Timing

- User requested 1.5-second notifications and reported delayed On/Off switching.
- Reduced default polling delay from 1500 to 250 ms. Kept 500 ms debounce/read timeout and existing HID/state/switching behavior.
- Backed up live settings under `publish/settings-backups/` and changed only PollIntervalMs from 1500 to 250 using approved filesystem access. Verified the saved value; restart required. No audio defaults or startup registration changed.
- Changed native notification duration argument from 2000 to 1500 ms. Verified Microsoft documentation says modern Windows ignores that argument in favor of system settings and explained that exact dismissal is not enforced. Kept native notifications.
- Added 12 timing/default regression checks; all 34 preference/timing checks passed. Published successfully to `publish/FractalAudioSwitcher-speed-review/` with command-line NuGetAudit=false as in prior local builds.
- Physical timing, notification duration, and earlier user-facing checks remain unverified. Old published builds and raw logs preserved.

## 2026-10-26 - Correct Startup Preference Capture

- User's screenshot showed a restore-unavailable warning immediately after launch. The 22:18:54 log confirmed Beosound active/default, followed by the false restore failure during initial Off handling.
- Corrected the missed startup path: refresh the current active non-Fractal output once before processing headset state, even when an old target is already saved. Preserve the saved preference when the default is Fractal or unavailable; log startup capture exceptions and continue.
- User clarified that boot normally starts with an external non-Fractal speaker, which this behavior now respects.
- All 22 preference regression checks passed (four startup-specific additions). Release build passed with zero warnings/errors. Published separately to `publish/FractalAudioSwitcher-startup-review/`; prior builds preserved.
- No live settings, audio defaults, startup registration, or raw logs changed during verification. Actual startup warning suppression and physical On/Off switching await user testing.

## 2026-10-26 - Restore Target Refresh

- User reported successful switches to Fractal but failure to switch back and deferred the earlier physical tests.
- Read existing settings and logs: saved Beosound ID ended in `ef7f3b07-822d-49fe-8317-04c0ab6e6b22`, while active Beosound endpoint in October 24/26 logs used `c4a636d1-5cd8-4bab-8d97-59b31e4448cc`. Logs recorded restore-unavailable warnings and successful Fractal switches.
- User explicitly authorized remembering the current non-Fractal output before each headset switch. Removed the capture-once guard on that path, added shared active/non-headset capture checks, and avoided redundant preference writes.
- Added 18 regression checks against production saving logic using isolated settings: outdated ID replacement, changing speaker between cycles, reload persistence, renamed speakers, absent/inactive defaults, headset exclusion by resolved ID/configured ID/name, and preservation of timing preferences.
- Build succeeded; initial build retained the earlier NU1900 metadata warning. Tests and publishing succeeded with command-line NuGetAudit=false, without changing project audit settings.
- Published to `publish/FractalAudioSwitcher-restore-review/`, retaining previous builds. Live settings were read only; raw logs and startup registration were not changed. No hardware polling or active audio switching test was performed. User must select the intended speaker before the next headset-on transition for the outdated saved entry to be replaced.

## 2026-10-26 - Low-Risk Runtime Maintenance

- User authorized the three proposed maintenance changes after reviewing the plan.
- Added a current-user/session named mutex to normal startup. Duplicate copies exit before app initialization; existing diagnostic dispatch remains separate.
- Fixed PNG icon ownership using a cloned managed icon and guaranteed destruction of the temporary native handle.
- Suppressed identical routine state/reason and HID interface messages. Interface logs include device path; device absence resets the selection cache. Warnings/errors and switching decisions are unchanged.
- Built in Release successfully with zero warnings/errors before publishing.
- Isolated Windows checks passed: built/copied/published duplicate executables exit successfully, mutex is available after normal release and helper termination, 1000 PNG icon create/use/dispose cycles show no GUI resource growth, theme/white icons produce usable images, and logging retains transitions/reasons/metadata changes/reconnection reset/repeated warnings/errors.
- Verification harness is local under ignored `publish/verification-20261026/`. It exercises production sources without hardware polling or active switching. Reconnection reset is simulated; physical reconnect remains unverified.
- Published to separate `publish/FractalAudioSwitcher-review/`, preserving the previous executable. Publish succeeded with NU1900 (online vulnerability metadata unavailable).
- Actual headset transitions, visible tray/theme behavior, normal UI Exit/relaunch, and login startup remain pending user confirmation. No higher-risk items were changed; existing settings, startup registration, and raw app logs were not modified.

## 2026-10-26 - Source Review And Documentation Refresh

- Reviewed production code, requirements, research, and historical validation without launching the app or diagnostics.
- Added a root README and build/publish guide. Original publish invocation was not recorded; documented a reconstructed Windows x64 framework-dependent single-file command with external assets, explicitly not rerun or release-validated.
- Updated stale research descriptions and open questions to distinguish implemented choices from unresolved behavior.
- Recorded source-review findings: retry control flow, persistent restore target, timeout mapping mismatch, effective debounce latency, and background maintenance opportunities.
- User authorized documentation cleanup only at this stage; duplicate-instance protection, icon handle cleanup, and logging reduction remain proposals for discussion.
- Verification: reviewed documentation against source and local release artifacts; no source, project configuration, published executable, settings, startup entry, or logs were changed. No build or hardware test was run for this documentation-only work.

## 2026-05-16 - Project Kickoff Documentation

Summary:

- Created the initial documentation structure for future human and AI collaboration.
- Captured current product direction, requirements, technical constraints, open questions, and protocol findings.
- No production code changes were made.

Current state:

- Project is still in discovery-to-requirements phase.
- Existing code is diagnostic-focused.
- The next implementation step should be a dry-run state detector before any real audio switching.

Important source observations:

- Fractal Scape dongle appears as VID `0x36BC`, PID `0x0001`.
- Candidate status HID interface: usage page `0xFF00`, usage `0x0001`, 64-byte input/output reports.
- Recent active polling logs show successful `WriteFile` probes using report ID `0x02` and command bytes beginning `F1 21`.

## 2026-05-16 - Requirement Direction From User

Summary:

- User clarified the desired app shape and behavior.
- The app should be an executable with no main UI, running only from the taskbar/system tray.
- Headphone status should be reduced to two user-facing states: on and off.
- "Can read status" means headphone on; "cannot read status" means headphone off.
- The app should switch Windows audio output to the headphone when on and to the default device when off.
- The app should send a notification whenever switching happens.

Follow-up clarifications:

- The headphone-off target should be the specific non-headphone output device selected by the user in Windows audio output settings.
- If Windows cannot reliably expose that choice after the app switches to the headphone, ask a follow-up or use configuration for the target device.
- Switching should happen as fast as possible, with only enough debounce to avoid rapid flapping or system issues.
- Rapid flapping means repeated on/off/on/off transitions in a short period, usually from brief read failures rather than real physical state changes.
- The first tray menu only needs Exit.
- Notifications should use whichever implementation is easiest and reliable first.
- Do not switch communications devices or microphones; only switch normal audio output/speaker devices.

Additional clarifications:

- Do not show a confirmation window before switching.
- Proposed debounce is `500 ms`, adjustable up to `1000 ms` if testing shows false switches.
- Tray menu should include read-only status, such as `Device: On` or `Device: Off`, plus Exit.
- Use the Fractal Design logo as the tray icon if an asset is available and acceptable to use.
- Use only the Fractal Design geometric mark for the tray icon; do not include the Fractal Design text/wordmark.
- Tray icon should automatically adapt to Windows theme: black logo for Light Mode and white logo for Dark Mode.
- To validate default output detection, capture the current normal render endpoint before headphone switching, switch to the headphone, then verify whether Windows still exposes the previous selected non-headphone endpoint by ID/friendly name.

Notification clarification:

- Successful switch notifications should clearly label the target output device, for example `Audio Device Switched to: Fractal Scape`.
- If restore to the original/default non-headphone output fails because that device is gone, show a warning notification and keep Fractal Scape as the active output.

## 2026-05-16 - Initial Production Build

Summary:

- Created the first production app under `src/FractalAudioSwitcher`.
- Added a `.NET 8` Windows Forms tray executable with no main window.
- Added config and logging under `%APPDATA%\FractalAudioSwitcher\config.json` and `%LOCALAPPDATA%\FractalAudioSwitcher\logs`.
- Added HID enumeration and `02 F1 21` polling for VID `0x36BC`, PID `0x0001`.
- Added Core Audio render endpoint enumeration and default render switching for Console and Multimedia roles only.
- Added debounced switch decisions, tray status, Exit menu item, balloon notifications, and theme-aware tray icon loading from black/white geometric mark assets.
- Added `--diagnose` mode for one-shot verification without leaving the tray app running.

Verification:

- `dotnet build FractalAudioSwitcher.slnx` succeeded with 0 warnings and 0 errors.
- `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --diagnose` succeeded.
- Diagnostic run found active render endpoints including `Headset Earphone (Fractal Scape Dongle)` and current default `Speakers (Beosound Explore)`.
- Diagnostic HID poll returned `Headset: Off | F1 21 status poll timed out.`

Notes:

- Active switching is enabled by default (`DryRun = false`) because the user approved phases 1-9 without the earlier safety delay.
- Restore target is captured automatically from the current non-headphone default before the first switch to the Fractal endpoint.
- If restore target is unavailable, the app warns and keeps Fractal Scape active.

## 2026-05-16 - Switching Failure Fix

Summary:

- Fixed the `IPolicyConfig` COM interface layout by adding the missing `ResetDeviceFormat` slot before `SetDeviceFormat`.
- Added switch-attempt failure notifications when Windows rejects a real switch request.
- Changed switch state bookkeeping so failed attempts can retry instead of being treated as completed.
- Suppressed the initial false restore warning when the app starts in `Off` state without a captured restore target.
- Added direct switching diagnostics:
  - `--test-switch-current-defaults`
  - `--test-switch <name hint>`

Verification:

- `dotnet build FractalAudioSwitcher.slnx` succeeded with 0 warnings and 0 errors.
- `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch Fractal` switched Console and Multimedia defaults to `Headset Earphone (Fractal Scape Dongle)` with HRESULT `0x00000000` and verified both roles.
- `dotnet run --project src\FractalAudioSwitcher\FractalAudioSwitcher.csproj -- --test-switch Beosound` restored Console and Multimedia defaults to `Speakers (Beosound Explore)` with HRESULT `0x00000000` and verified both roles.
- Published updated executable to `publish\FractalAudioSwitcher`.

## 2026-05-16 - Core Functionality Validated

Summary:

- User confirmed the functionality is working perfectly.
- Headset on/off detection is correct.
- Audio output switching now works.
- Future work should avoid changing the main logic and focus on small UX tasks such as notification behavior, switching speed, tray logo/icon polish, and related ergonomics.

## 2026-05-16 - Notification Text And Popup Polish

Summary:

- Replaced native tray balloon notifications with a lightweight custom WinForms popup.
- Success notifications now show a solid green dot.
- Warning/failure notifications now show a solid red dot.
- Popup duration is now 2 seconds.
- Updated notification text for switch failure, restore failure, and missing Fractal output without changing detection or switching logic.

Verification:

- `dotnet build FractalAudioSwitcher.slnx` succeeded with 0 warnings and 0 errors.
- Published updated executable to `publish\FractalAudioSwitcher`.

## 2026-05-16 - Reverted To Native Text-Only Notifications

Summary:

- Removed the custom borderless notification popup and colored dot UI because it rendered incorrectly.
- Restored native Windows tray balloon notifications.
- Notifications now use `ToolTipIcon.None`, keep the shortened text, and use a 2 second duration.
- No detection or switching logic was changed.

Verification:

- `dotnet build FractalAudioSwitcher.slnx` succeeded with 0 warnings and 0 errors.
- Published updated executable to `publish\FractalAudioSwitcher`.

## 2026-05-16 - App Executable Icon Update

Summary:

- Added `icon_black.ico` generated from the supplied black Fractal logo.
- Changed the embedded executable icon to use the black `.ico`.
- Left runtime tray icon theme behavior unchanged.
- No detection, switching, or notification logic was changed.

Verification:

- `dotnet build FractalAudioSwitcher.slnx` succeeded with 0 warnings and 0 errors.
- Published updated executable to `publish\FractalAudioSwitcher`.

## 2026-05-16 - Start With Windows Toggle

Summary:

- Added a per-user Windows startup registration feature using `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.
- Added a checkable tray menu item: `Start with Windows`.
- The feature writes/removes the current executable path and does not require admin rights.
- No headset detection, switching, or notification logic was changed.

Verification:

- `dotnet build FractalAudioSwitcher.slnx` succeeded with 0 warnings and 0 errors.
- Published updated executable to `publish\FractalAudioSwitcher`.

## 2026-05-16 - Reference Folder Removed

Summary:

- Confirmed production source and solution do not reference `reference/`.
- Deleted the raw `reference/` folder containing early hypothesis and external reference materials.
- Kept project documentation that summarizes the reference findings for future context.

Verification:

- `dotnet build FractalAudioSwitcher.slnx` succeeded with 0 warnings and 0 errors after deletion.

## 2026-05-16 - Initial Build Officially Complete

Summary:

- User declared the project has officially finished the initial build stage.
- Documentation was updated to reflect that the app is now a validated functional build rather than a kickoff/pre-coding project.
- Future work should be treated as UX polish, packaging/distribution, startup ergonomics, or confirmed bug fixes.
- The main headset detection and Core Audio switching path remains frozen unless a real regression is found.
