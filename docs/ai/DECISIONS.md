# Decision Log

## 2026-10-26 - 500 ms Polling And Permanent Per-User Package

Decision: user selected 500 ms polling as a compromise between responsiveness and repeated device enumeration. Keep 500 ms debounce/read timeout. Package version 1.1.0 with a bundled Windows x64 .NET runtime and a PowerShell installer launched by Install.cmd, using a fixed per-user folder, sign-in startup, Start menu shortcut, and uninstall registration. Preserve settings/logs; back up settings before changing polling. User performs installation.

Reason: user requested lower polling frequency, reliable startup, an installable package, and Git push. A bundled runtime avoids a separate prerequisite. No external installer compiler is required.

Status: implemented; 34 regression checks and isolated final-ZIP installation checks passed. Actual user installation/sign-in behavior remains pending.

## 2026-10-26 - Faster Polling With Existing Confirmation Rules

Decision: reduce the polling delay to 250 ms while retaining the 500 ms debounce and read timeout. Update the owner's existing 1500 ms polling setting with a backup. Request 1500 ms for native notifications without replacing their UI.

Reason: user requested shorter notifications and reported slow switching in both directions. More frequent observations reduce waiting without changing report classification or removing debounce. Native Windows notification duration remains OS-controlled; this limitation was explained.

Status: implemented; 34 regression checks and publishing passed. Hardware speed and actual notification duration not verified.

## 2026-10-26 - Respect The Already Selected Output At Startup

Decision: refresh the remembered active non-Fractal default at app startup before processing the first headset state, as well as before switching to the headset. Do not overwrite the speaker preference when Fractal or no suitable default is selected.

Reason: confirmed startup warning caused by a stale target despite Beosound already being the active Windows default. User clarified normal boot uses an external speaker.

Status: implemented; build and preference checks passed. Physical confirmation pending.

## 2026-10-26 - Refresh Restore Preference Before Headset Switching

Decision: replace the capture-once behavior with a fresh capture of the current active non-Fractal Windows output immediately before each automatic headset switch. Persist its current ID and name. Preserve the prior preference if Fractal is already default or no suitable current output exists, and prevent initial Off capture from remembering Fractal.

Reason: logs confirmed the saved speaker ID was outdated. The user chose refreshing the actual current Windows selection instead of relying indefinitely on the original saved ID.

Status: explicitly approved and implemented. Isolated regression checks passed; physical validation deferred by the user. Stable ID lookup, name-based recovery, continuous default tracking, and retry behavior are outside this change.

Record durable decisions here. Keep entries short and dated.

## 2026-05-16 - Documentation-First Kickoff

Decision:

Create a project documentation structure before production coding.

Reason:

The project has useful discovery artifacts already, but future AI sessions need a compact, durable way to understand requirements, protocol findings, open questions, and safe next steps.

Status:

Accepted.

## 2026-05-16 - Windows First

Decision:

Treat Windows as the first supported platform.

Reason:

The current codebase targets `net8.0-windows`, uses Windows Core Audio APIs, and the user workspace is Windows-based.

Status:

Accepted.

## 2026-05-16 - Diagnostic Writes Stay Out Of Normal Mode

Decision:

Normal switching mode should not send experimental HID writes. Active HID probes belong in diagnostic mode until the protocol is validated.

Reason:

The current active polling tool is for protocol discovery. Separating discovery from normal operation reduces the chance of unsafe or surprising device behavior.

Status:

Accepted.

## 2026-05-16 - F1 21 Status Request Validated

Decision:

Option C testing validated the `F1 21`-style status request for this project.

Reason:

Local testing confirmed this request path is suitable for active status polling. The remaining protocol work is response classification, not request discovery.

Status:

Accepted.

## 2026-05-16 - Taskbar-Only Executable

Decision:

The app should be an executable with no main UI and should run only in the Windows taskbar/system tray area.

Reason:

The desired experience is a quiet background utility, not an interactive control panel.

Status:

Accepted.

## 2026-05-16 - Two-State Headphone Model

Decision:

The app should communicate Fractal headset status as simple on/off for normal behavior, with unknown/error reserved for unexpected read failures. Headphone off means only USB/HID gone or inactive zeroed report such as `02 00 00 00 ...`.

Reason:

For this app, the useful behavior is whether audio should switch to the headphone or back to the normal default output. The technical signal can be simplified for the user.

Status:

Accepted.

## 2026-05-16 - Switch Notifications

Decision:

The app should send a notification whenever it switches Windows audio output. Success notifications must clearly name the target output device, for example `Audio Device Switched to: Fractal Scape`.

Reason:

The app has no main UI, so notifications provide visibility into automatic switching decisions.

Status:

Accepted.

## 2026-05-16 - Restore Failure Behavior

Decision:

If switching back to the original/default non-headphone output fails because that device is unavailable or gone, show a warning notification and keep Fractal Scape as the active output device.

Reason:

Picking another device automatically could be surprising. Keeping the known working headset output is safer and easier to debug.

Status:

Accepted.

## 2026-05-16 - Headphone-Off Target

Decision:

When the headphone is off, switch back to the specific non-headphone output device selected by the user in Windows audio output settings.

Reason:

The user wants the app to respect their Windows audio output preference rather than choosing an arbitrary fallback.

Status:

Accepted, pending technical validation of whether Windows exposes that target reliably after the app changes output.

## 2026-05-16 - Fast Switching With Minimal Debounce

Decision:

Switch as fast as possible without creating system issues or rapid on/off switching loops. Do not show a confirmation window. Use a short debounce/pause if needed, initially proposed as `500 ms`.

Reason:

The utility should feel immediate, and the user does not want any prompt before switching. A tiny debounce is less intrusive and can prevent false toggles from brief HID read failures.

Status:

Accepted.

## 2026-05-16 - Minimal Tray Menu

Decision:

The first version's tray menu should include read-only status, such as `Device: On` or `Device: Off`, plus Exit.

Reason:

The user wants no main UI, but a read-only tray status is useful for debugging.

Status:

Accepted.

## 2026-05-16 - Output Only

Decision:

Only switch normal audio output/speaker devices. Recommended behavior is to switch Console and Multimedia render roles, but not microphone/capture or Communications defaults.

Reason:

The app's purpose is audio output switching only.

Status:

Accepted.

## 2026-05-16 - No-UI Default Device Capture

Decision:

Before the first automatic switch to Fractal Scape, capture and persist the current non-headphone render endpoint ID as the restore target. Use configuration only if automatic detection fails.

Reason:

The app has no settings UI, so automatic capture preserves the user's Windows-selected output without adding setup friction.

Status:

Recommended, pending implementation validation.

## 2026-05-16 - Fractal Logo Tray Icon

Decision:

Use only the Fractal Design geometric mark as the tray icon, not the text/wordmark. The icon should adapt to Windows theme: black mark in Light Mode and white mark in Dark Mode.

Reason:

The tray icon should be recognizable and tied to the device/app purpose.

Status:

Accepted, pending black/white geometric mark asset availability.

## 2026-05-16 - Production App Stack

Decision:

Build the first production app as a `.NET 8` Windows Forms `WinExe` using `NotifyIcon` for system-tray behavior.

Reason:

The product needs a Windows-only no-main-window executable with tray status, Exit, notifications, native HID access, and Core Audio integration. Windows Forms provides the tray/message-loop pieces without adding external dependencies.

Status:

Accepted and implemented in `src/FractalAudioSwitcher`.

## 2026-05-16 - Active Switching Enabled In Initial Build

Decision:

Ship the initial build with active switching enabled by default instead of dry-run mode.

Reason:

The user explicitly approved phases 1-9 and said there was no need to be safe for now.

Status:

Accepted.

## 2026-05-16 - Core Switching Logic Frozen

Decision:

Treat the current headset state detection and Core Audio switching logic as validated and stable. Future updates should avoid changing the main detection/switching flow unless fixing a confirmed regression.

Reason:

The user confirmed the app now detects headset on/off correctly and switches output devices successfully. Near-term work should focus on small user experience improvements such as notifications, switching speed, tray behavior, logo/icon polish, packaging, and startup ergonomics.

Status:

Accepted.
