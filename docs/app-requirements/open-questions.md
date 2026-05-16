# Open Questions

Status: Draft

## Product Questions

- After validation, can Windows reliably expose the specific non-headphone output device selected by the user in audio output settings after the app switches to the headphone, or do we need a configured fallback endpoint?
- Is `500 ms` the right debounce after real-world testing, or should it be adjusted toward `1000 ms`?

## Protocol Questions

- Which response pattern proves that the app can read headset status?
- Are responses stable across sleep/wake, USB reconnect, and headset battery states?
- Which HID interface should normal mode open: `0xFF00`, `0xFF13`, or another interface?

## Windows Audio Questions

- Which Core Audio API path should be used for setting the default render endpoint?

## Packaging Questions

- Should the app ship as a single-file executable?
- Should it install at startup?
- Should logs rotate automatically?
- Should user configuration be stored beside the executable, under `%APPDATA%`, or both?
- Confirm final source for the black and white Fractal Design geometric mark assets.
