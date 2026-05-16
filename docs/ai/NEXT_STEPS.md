# Next Steps

## Initial Build Status

Initial build is complete.

Validated capabilities:

- Windows tray app with no main window.
- Fractal Scape on/off detection.
- Automatic Windows render output switching.
- Native text-only notifications.
- Theme-aware tray icon assets.
- `Start with Windows` tray toggle.
- Published executable under `publish/FractalAudioSwitcher/`.

## Core Logic Caution

Core functionality is user-validated. Do not change the main headset detection or audio switching logic unless a confirmed regression appears.

## Current Post-Build Next Steps

Core functionality is user-validated. Do not change the main headset detection or audio switching logic unless a confirmed regression appears.

Recommended future tasks:

1. Polish notification wording, timing, and failure/success visibility.
2. Tune perceived switching speed without destabilizing detection.
3. Improve tray logo/icon quality and theme behavior.
4. Improve packaging, installer/distribution, and update ergonomics.
5. Keep logs and diagnostics available, but avoid core logic refactors during UX-only work.
