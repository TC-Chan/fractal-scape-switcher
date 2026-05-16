# Functional Requirements

Status: Draft

## Device Detection

- Detect HID devices with Fractal vendor ID `0x36BC`.
- Recognize the current Fractal Scape dongle product ID `0x0001`.
- Enumerate all HID interfaces for the dongle.
- Prefer the likely status interface with usage page `0xFF00`, usage `0x0001`, input length `64`, and output length `64`.
- Log detected interfaces with VID, PID, product name, manufacturer, usage page, usage, report lengths, and device path.

## Headset State Detection

- Poll the selected Fractal HID status interface.
- Track raw response bytes and byte-level diffs.
- Convert raw status into a small internal state model.
- Required user-facing states:
  - headphone on
  - headphone off
- Internal diagnostic states may include:
  - unknown
  - dongle unavailable
- Interpret headphone on as: the app can read an active expected Fractal headset status.
- Interpret headphone off only when:
  - the user unplugged the USB dongle and the HID device is gone
  - the app reads an inactive/zeroed report, such as `02 00 00 00 ...`
- Treat any other status-read failure as unknown/error, not headphone off.
- Communicate the state as on/off in notifications and logs, even if the underlying technical cause is docked, charging, powered off, unavailable, or unreadable.
- Do not rely on a single unvalidated byte until protocol behavior is confirmed across dock, undock, power off, and power on scenarios.

## Audio Device Discovery

- Enumerate Windows render endpoints.
- Read device ID, friendly name, and state.
- Detect default render device changes.
- Filter capture/input devices out of switching decisions.
- Do not switch microphone, capture, or communications devices.
- Resolve the user's preferred non-headphone output device from Windows audio output settings if Windows exposes it reliably.
- If Windows does not expose the user's preferred non-headphone output reliably, require the user to configure the target output device.

## Audio Switching

- Switch the Windows audio output device to the Fractal Scape headphone when headphone state changes to on.
- Switch the Windows audio output device to the specific non-headphone output device selected by the user in Windows audio output settings when headphone state changes to off.
- If switching back to the original/default non-headphone output device fails because that device is unavailable or gone, keep Fractal Scape as the active output device.
- Do not automatically choose a different fallback output device when the original/default non-headphone output device is gone.
- Avoid repeated switching when the target endpoint is already default.
- Switch as fast as possible without causing repeated on/off switching or Windows endpoint errors.
- Do not show a confirmation window before switching.
- Use a short debounce/pause instead of a confirmation prompt if needed.
- Proposed debounce: require the new state to remain stable for `500 ms` before switching.
- If testing shows false switches, increase debounce in small steps up to `1000 ms`.
- Rapid flapping means the app sees repeated on/off/on/off transitions over a short period, often because a status read briefly fails even though the physical headset state did not truly change.
- Provide a dry-run mode that logs intended switches without changing defaults.
- Only switch normal audio output/render devices. Do not switch the Windows communications device or microphone.
- Recommended render role behavior: switch both Console and Multimedia render defaults, but never switch Communications.
- Recommended implementation for default/original output restore: capture and persist the non-headphone endpoint ID before switching to Fractal Scape; if the endpoint later cannot be found, warn and keep Fractal Scape active.

## Notifications

- Send a user-visible Windows notification whenever the app switches audio output.
- Successful switch notification text must clearly include the resulting output target.
- Recommended success format: `Audio Device Switched to: {OutputDeviceName}`.
- If switching back to the original/default non-headphone device fails because the device is unavailable or gone, send a warning notification.
- Recommended warning format: `Audio Device Switch Failed: {OriginalDeviceName} is unavailable. Keeping Fractal Scape as output.`
- Use whichever notification path is easiest and reliable first, such as tray balloon notifications before richer toast notifications.
- Do not send notifications for repeated polls with no state change.
- Do not send notifications for skipped switches unless the skip is caused by an error that needs user attention.

## Configuration

- Allow configuration of:
  - headset render endpoint name or ID
  - user-selected non-headphone output endpoint name or ID, if Windows audio output settings cannot be detected reliably
  - polling interval
  - debounce/cooldown timing
  - dry-run versus active switching
  - log location
- Prefer a simple local config file for early versions.
- Recommended no-UI setup path: automatically capture the current non-headphone Windows output before the first headphone switch; use config only as a fallback if automatic detection fails.

## Logging

- Log startup configuration.
- Log detected HID interfaces.
- Log detected audio render endpoints.
- Log raw HID state changes in diagnostic mode.
- Log every switch decision and skipped switch decision.
- Keep logs local.

## User Interface

- The app must be an executable app with no main window.
- The app must run in the Windows taskbar/system tray area only.
- The tray presence should allow the user to know the app is running.
- The tray icon must use only the Fractal Design geometric mark.
- The tray icon must not include Fractal Design text/wordmark.
- The tray icon must be black when Windows is in Light Mode.
- The tray icon must be white when Windows is in Dark Mode.
- The tray icon should update automatically when the user changes Windows theme while the app is running.
- If a tray menu exists, expected minimum actions are:
  - read-only current status label, such as `Device: On` or `Device: Off`
  - exit
- A full settings UI is not required for the first version.
