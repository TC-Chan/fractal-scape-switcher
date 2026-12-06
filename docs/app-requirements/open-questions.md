# Open Questions

Status: reviewed against source on 2026-10-26. Implementation choices do not imply new hardware validation.

## Product Questions

- Decided and implemented: refresh persisted restore ID and name from the current active non-Fractal output before every headset switch; preserve the previous target when Fractal is already selected. Continuous tracking of manual selections while the headset is On is not implemented.
- What should startup do when the headset is Off, Windows still defaults to it, and no non-headset restore target exists?
- Is current switching latency acceptable? Evaluate the 1500 ms polling delay and 500 ms debounce together before tuning.

## Protocol Questions

- Current code recognizes `02 F1 21`, uses response index 19 for disconnection, and treats read timeouts as Off. Are these reliable across hardware scenarios, and should timeouts instead be Unknown as specified in the requirements?
- What complete response length should classification require?
- Are responses stable across sleep/wake, USB reconnect, and headset battery states?
- Implemented interface preference: `0xFF00`, usage `0x0001`, 64-byte input/output. No new interface choice is pending.

## Windows Audio Questions

- Implemented: `IPolicyConfig`, setting and verifying Console and Multimedia render defaults, leaving Communications and capture defaults alone.
- How should failed switches recover when the endpoint becomes available without a new headset transition?

## Packaging Questions

- Is distribution intended beyond the owner's computer?
- Existing publish output is an executable plus external assets; the reconstructed command is in `../build-and-publish.md`. Should future packaging bundle the runtime or include an installer?
- Implemented startup: optional per-user **Start with Windows** tray toggle.
- Should logs roll over by size/date while preserving raw logs? Current project instructions prohibit deleting raw logs.
- Implemented settings location: `%APPDATA%\FractalAudioSwitcher\config.json`. What recovery behavior should preserve preferences when that file is malformed?
- Black/white assets exist under `src/FractalAudioSwitcher/Assets`; their provenance and distribution permission remain unconfirmed in these docs.
