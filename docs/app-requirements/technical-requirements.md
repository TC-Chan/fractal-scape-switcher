# Technical Requirements

Status: Initial build complete / living requirements

## Platform

- Primary platform: Windows.
- Current target framework: `.NET 8` with `net8.0-windows`.
- Current language: C#.

## Existing Project Shape

- The production app lives under `src/FractalAudioSwitcher`.
- The root contains documentation, the production source tree, and published app output.
- The initial build is complete and user-validated.
- The old raw `reference/` folder was removed after confirming the production source and solution do not depend on it.
- The app is a no-main-window executable that runs from the Windows taskbar/system tray.

## Windows Audio Integration

- Use Windows Core Audio APIs for render endpoint enumeration and audio-device change notifications.
- The app uses Core Audio endpoint enumeration and `IPolicyConfig` default endpoint switching.
- Switching must target render endpoints only.
- The app must be able to switch to the Fractal Scape output when headphone state is on.
- The app must be able to switch back to the specific non-headphone output device selected by the user in Windows audio output settings when headphone state is off.
- The app must not switch capture devices, microphones, or communications-device defaults.
- Recommended role strategy: set normal render defaults for Console and Multimedia roles, and leave Communications unchanged.

## App Runtime

- The app should be packaged as an executable.
- The app should not show a console window or main application window during normal use.
- The app should expose presence and basic controls through the Windows taskbar/system tray.
- The app should send a user-visible notification whenever it switches audio output.
- Success notifications must include the exact output device name the app switched to.
- Restore-failure notifications must warn the user when the original/default non-headphone output device is unavailable or gone.
- The app should keep running until the user exits it or Windows shuts down.
- The first version's tray menu should include a read-only status label, such as `Device: On` or `Device: Off`.
- The first version's tray menu should include an Exit action.
- The app should use only the Fractal Design geometric mark as its tray icon, subject to asset availability and usage rights.
- The app should not use the Fractal Design text/wordmark in the tray icon.
- The tray icon should be theme-aware:
  - use a black Fractal logo when Windows is in Light Mode
  - use a white Fractal logo when Windows is in Dark Mode
- The app should detect Windows app/theme changes while running and refresh the tray icon if the user switches theme.

## Default Output Detection Validation

To make sure the app can restore the user's intended non-headphone output device:

- Enumerate all active Windows render endpoints and record endpoint ID, friendly name, state, and default-role status.
- Before switching to the Fractal Scape headphone, capture the current default render endpoint for normal audio output.
- Switch to the Fractal Scape headphone in dry-run or test mode.
- Query Windows again to see whether the previous non-headphone endpoint remains identifiable by endpoint ID and friendly name.
- Verify whether Windows exposes the "Set as default sound device" selection shown in Windows Sound Properties as a role-specific default endpoint.
- If the previous non-headphone endpoint cannot be recovered reliably after switching, store the user's chosen non-headphone endpoint in app configuration.
- If the configured or detected non-headphone endpoint is unavailable when headphone state becomes off, leave Fractal Scape as the active output device and notify the user.
- Do not use microphone/capture endpoints or communications defaults for this detection.
- Recommended detection strategy: persist the non-headphone endpoint ID captured immediately before the first automatic switch to Fractal Scape.

## HID Integration

- HID diagnostics currently use Windows HID APIs through P/Invoke.
- Safe discovery rules:
  - Metadata enumeration may open devices with zero desired access.
  - Passive input monitoring may use read-only handles.
  - Active polling may send probes only in diagnostic mode.
- Normal app mode should use the smallest known-safe HID interaction needed for state detection.
- Option C testing validated the `F1 21`-style status request for active status polling.
- Before active polling becomes normal app behavior, document the expected response pattern and failure/timeout handling in `docs/research/hid-protocol-notes.md`.
- Recommended HID strategy: use the validated `F1 21`-style status poll after confirming it distinguishes active report, inactive zeroed report, USB/HID gone, and unknown/error cases.

## Known Fractal Scape HID Interfaces

Observed Fractal Scape dongle:

- VID: `0x36BC`
- PID: `0x0001`
- Product: `Fractal Scape Dongle`
- Manufacturer: `Fractal`

Observed interfaces:

- usage page `0x000C`, usage `0x0001`, input `2`, output `0`
- usage page `0xFF13`, usage `0x0001`, input `62`, output `62`
- usage page `0x000B`, usage `0x0005`, input `2`, output `2`
- usage page `0xFF00`, usage `0x0001`, input `64`, output `64`

The `0xFF00` / 64-byte interface is currently the strongest candidate for status polling.

## Historical Reference Notes

The raw `reference/` folder has been removed. Historical findings from early hypothesis tests and external ScapeCtl analysis are retained in `docs/research/` and `docs/ai/SESSION_LOG.md`.

Useful retained reference claims:

- It polls command bytes resembling `F1 21` for monitor status, matching the locally validated Option C direction.
- It uses script triggers for headset power/connect events.
- Its notes mention that `F1 21` byte 18 may be more reliable for presence than another unsolicited report field.
- Its docs describe Windows trigger scripts as a possible audio switching strategy, though the app itself does not switch audio.

Remaining byte-position claims should be treated as historical hints unless revalidated.

## Safety Requirements

- Keep diagnostic mode and normal switching mode separate.
- Do not run undocumented HID write probes in normal switching mode.
- Log active HID writes clearly when used.
- Do not require administrator rights unless unavoidable.
- Do not make network calls.
- Do not collect telemetry.

## Build And Verification

Before future implementation work is considered complete:

- Run `dotnet build`.
- Run the relevant diagnostic or app manually.
- Confirm logs are produced.
- Confirm the app exits cleanly.
- For changes touching switching, use diagnostic commands before normal tray testing.
- Confirm the app runs without a main window in normal mode.
- Confirm a notification appears when a switch happens.
- Confirm successful switch notifications use `Audio Device Switched to: {OutputDeviceName}` or equivalent wording with the device name.
- Confirm restore failure warns the user and keeps Fractal Scape as the active output device when the original/default device is gone.
- Confirm the tray menu shows the current read-only `Device: On` or `Device: Off` status.
- Confirm the tray icon uses only the Fractal Design geometric mark, or a documented placeholder if the mark asset is not available yet.
- Confirm the tray icon does not include Fractal Design text/wordmark.
- Confirm the tray icon is black in Windows Light Mode and white in Windows Dark Mode.
- Confirm the tray icon updates if the Windows theme changes while the app is running.
