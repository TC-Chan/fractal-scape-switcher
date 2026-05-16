# Product Requirements

Status: Draft

## Product Summary

Fractal Audio Switcher is a Windows executable background utility that automatically switches the default audio output device when a Fractal Design Scape headset changes between two simple states: headphone on or headphone off.

The app should have no main UI. It should run from the Windows taskbar/system tray area only, watch the headset status, switch output devices, and send a notification whenever it performs a switch.

## Problem

Windows does not automatically switch audio output in the exact way desired when the Fractal Scape headset is worn or placed back on the charger. Existing discovery work suggests the headset dongle exposes HID status interfaces that can be polled to detect whether the app can read headset status. Windows Core Audio APIs can observe and eventually control audio endpoint state.

## Target User

- A Windows user with a Fractal Design Scape wireless headset and dongle.
- Wants audio output to move automatically between the headset and the normal default output device.
- Prefers a taskbar/system-tray utility with no main window.
- Wants clear notifications only when audio switching actually happens.

## Goals

- Detect the Fractal Scape headset as either on or off.
- Treat "can read active headset status" as headphone on.
- Treat only USB/HID removal or an inactive zeroed status report as headphone off.
- Switch Windows audio output to the headphone when it is on.
- Switch Windows audio output to the specific non-headphone output device selected by the user in Windows audio output settings when the headphone is off.
- Send a notification whenever the app switches audio output.
- Run quietly in the taskbar/system tray with no main UI.
- Be safe during HID protocol discovery and normal operation.
- Keep enough logs to troubleshoot incorrect switching.
- Preserve clear documentation so future AI sessions can resume without re-discovering the project.

## Non-Goals For First Version

- Full Fractal headset control surface.
- EQ editing.
- RGB control.
- Sidetone or ANC control.
- Cross-platform support.
- Cloud sync, telemetry, accounts, or network services.
- Replacing Fractal Adjust Pro.
- A full settings window for the first version, unless needed to complete setup.

## First Useful Version

The first useful version should:

- Run as a built executable app with no main UI.
- Appear only in the Windows taskbar/system tray area.
- Use only the Fractal Design geometric mark as the tray icon, not the Fractal Design text/wordmark.
- Automatically adapt the tray icon to Windows theme:
  - black logo in Light Mode
  - white logo in Dark Mode
- Show read-only tray status, such as `Device: On` or `Device: Off`, for debugging.
- Detect the Fractal Scape dongle by VID `0x36BC` and PID `0x0001`.
- Poll the likely status HID interface.
- Infer a two-state model:
  - headphone on: app can read the expected Fractal status.
  - headphone off: USB/HID is gone, or the status report is inactive/zeroed, such as `02 00 00 00 ...`.
  - unknown/error: any other failure to read status.
- Switch the Windows default render endpoint between:
  - Fractal Scape headset output.
  - The specific non-headphone output device selected by the user in Windows audio output settings.
- Send a notification each time a switch happens.
- Successful switch notifications must clearly name the output device, for example: `Audio Device Switched to: Fractal Scape`.
- If switching back to the original/default non-headphone device fails because that device is gone, show a warning notification and keep Fractal Scape as the output device.
- Log decisions and raw state changes enough to debug false positives.

## User Workflows

### Run The App

1. User starts the executable.
2. App runs in the taskbar/system tray with no main window.
3. App detects whether the headphone is on or off.
4. App switches the Windows audio output device when the state changes.
5. App sends a notification that states which output device is now active.

### Headphone On

1. App can read the expected Fractal headset status.
2. App interprets that as headphone on.
3. App switches Windows audio output to the Fractal Scape headphone.
4. App sends a switch notification.

### Headphone Off

1. App cannot read the expected Fractal headset status.
2. App interprets that as headphone off.
3. App switches Windows audio output to the specific non-headphone output device selected by the user in Windows audio output settings.
4. App sends a switch notification.

## Acceptance Criteria

- The app never sends experimental HID commands in normal switching mode unless those commands are documented and approved.
- The app can run for at least one normal work session without crashing.
- The app logs every audio switch with timestamp, reason, previous endpoint, and target endpoint.
- The app does not switch audio when the inferred state has not changed.
- The app does not show a confirmation window before switching.
- The app uses a short debounce/pause if needed, initially proposed as `500 ms`.
- The app sends a notification whenever it switches audio output.
- Switch notifications clearly label the target output device.
- Failed restore notifications clearly explain that the original/default output device is unavailable.
- If restore to the original/default output fails because the device is gone, the app keeps Fractal Scape as the output instead of selecting another device.
- The app has no main UI and runs from the taskbar/system tray only.
- The tray menu shows read-only current status and Exit.
- The tray icon uses the correct black or white Fractal logo for the current Windows theme.
- The project docs explain how a future AI session should continue the work.
