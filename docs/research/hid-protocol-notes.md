# HID Protocol Notes

Status: Draft / partially validated

## Current Production Mapping (2026-10-26 Source Review)

The production poller prefers the `0xFF00` / usage `0x0001` / 64-byte interface and sends `02 F1 21`. It treats device removal, a zeroed report, read timeout, or an `F1 21` response with index 19 equal to zero as Off. An otherwise recognized `F1 21` response is On; unexpected responses and other read failures are Unknown.

This summarizes code, not new protocol validation. Timeout-as-Off differs from the proposed mapping below. Exact presence-byte and response-length rules still need scenario-based confirmation before changes. Historical reference paths below describe the removed discovery materials.

## Device Identity

Observed Fractal Scape dongle:

- VID: `0x36BC`
- PID: `0x0001`
- Product: `Fractal Scape Dongle`
- Manufacturer: `Fractal`

## Observed HID Interfaces

From passive input monitor logs:

| Usage Page | Usage | Input Length | Output Length | Notes |
| --- | --- | ---: | ---: | --- |
| `0x000C` | `0x0001` | 2 | 0 | Consumer/media style interface candidate |
| `0xFF13` | `0x0001` | 62 | 62 | Vendor-defined candidate |
| `0x000B` | `0x0005` | 2 | 2 | Telephony style interface candidate |
| `0xFF00` | `0x0001` | 64 | 64 | Strongest status polling candidate |

## Option C Active Poll Validation

Option C testing validated the `F1 21`-style status request for this project.

Recent active poll logs show:

- Selected device group includes `0x36BC:0x0001`.
- Index `21` was a `64` byte input/output interface in at least one run.
- A successful `WriteFile` payload was observed:

```text
02 F1 21 00 00 00 00 00 ...
```

- A matching persistent read response was observed:

```text
02 F1 21 00 01 01 01 01 00 00 00 00 00 00 01 64 01 00 00 01 01 01 00 00 00 00 01 50 10 00 00 00 00 00 01 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00
```

- `HidD_GetInputReport` also returned report ID `0x02` with zeroed payloads in the same run, so normal `ReadFile`/persistent read may be the more useful response path for this command.

Validated request:

```text
02 F1 21 00 00 00 00 00 ...
```

Implementation note:

- Use the validated `F1 21`-style status request for active status polling.
- Prefer the response path proven by Option C testing.
- Continue validating exact response classification for on/off/unknown before enabling real switching.

## Reference Notes From ScapeCtl

The `reference/scapectl/` reference project claims:

- Monitor polling uses bytes resembling `F1 21` every 1.5 seconds. This aligns with local Option C validation.
- Some unsolicited reports may be noisy.
- A field in the `F1 21` response may be more reliable for headset presence.

Treat remaining byte-position claims as hints until validated in this project.

## Validation Needed

Capture the `F1 21` response for each scenario:

- headset docked and idle
- headset undocked and active
- headset powered off
- headset powered on
- dongle unplugged
- headset out of range, if practical
- low battery, if practical
- inactive/zeroed report, expected to resemble `02 00 00 00 ...`
- temporary read timeout or other read failure

For each capture, record:

- timestamp
- physical action
- selected HID interface
- request bytes
- response bytes
- inferred state
- confidence level

## Proposed State Mapping

- Headphone on: active expected Fractal status report is readable.
- Headphone off: USB/HID device is gone, or status report is inactive/zeroed, such as `02 00 00 00 ...`.
- Unknown/error: any other failure to read status, including unexpected response shape, transient timeout, access denied, malformed report, or unvalidated HID behavior.
