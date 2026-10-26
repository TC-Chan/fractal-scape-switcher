# Audio Switching Notes

Status: historical research with current implementation summary added 2026-10-26.

## Production Implementation

Production code under `src/FractalAudioSwitcher/Audio/CoreAudioController.cs` enumerates render endpoints and uses `IPolicyConfig` to set and verify Console and Multimedia defaults. Communications and capture defaults are left alone. A restore endpoint ID and name are persisted in settings and refreshed from the current active non-Fractal output immediately before each headset switch. If Fractal is already selected, the previous speaker preference is preserved. The app does not currently register endpoint-change callbacks; manual selections are captured at the next headset switch rather than continuously tracked.

The sections below describe the earlier discovery stage, not unfinished implementation work. The referenced raw `reference/` folder has been removed. Current limitations and remaining behavior questions are recorded in `../ai/AI_CONTEXT.md` and `../app-requirements/open-questions.md`.

## Historical Reference Code

`reference/hypothesis-tests/dotnet-hid-coreaudio/Program.cs` implements a Windows Core Audio notification logger. It listens for render-device events and logs:

- `OnDeviceAdded`
- `OnDeviceRemoved`
- `OnDeviceStateChanged`
- `OnDefaultDeviceChanged`
- `OnPropertyValueChanged`

That reference code was read-only and did not switch audio devices.

## Original Desired Behavior

The app should switch the Windows default render endpoint between:

- Fractal Scape headset output.
- The specific non-headphone output device selected by the user in Windows audio output settings when the headphone is off.

## Original Technical Work Plan

- Enumerate render endpoints and expose stable endpoint IDs.
- Determine whether Windows exposes the user's chosen non-headphone output device reliably after the app switches to the headphone.
- Validation method:
  - Read the current default render endpoint for normal audio output.
  - Record endpoint ID and friendly name for the selected non-headphone device.
  - Switch to the Fractal Scape headphone in a controlled test.
  - Query render endpoints and defaults again.
  - Confirm whether the original non-headphone endpoint can be recovered by endpoint ID.
- Add configuration for the non-headphone output target if Windows does not expose that preference reliably.
- Add a default-device switching implementation.
- Recommended render roles:
  - Console role
  - Multimedia role
- Do not switch Communications role if it changes the communications device separately from normal output.
- Add dry-run mode before active switching.

## Risks

- Windows default endpoint switching often relies on APIs that are less officially documented than endpoint notification APIs.
- Friendly names can change or collide.
- Endpoint IDs may change after driver reinstall or USB topology changes.
- Switching too quickly after a HID state change may race with Windows endpoint availability.

## Mitigations

- Store both friendly name and endpoint ID when possible.
- Re-resolve endpoints at startup.
- Debounce HID state changes.
- Log skipped switches with reasons.
- If restore to the original/default non-headphone endpoint fails because it is gone, do not pick another endpoint automatically; keep Fractal Scape active and notify the user.
- Keep dry-run mode easy to enable.
