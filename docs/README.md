# Project Documentation

This folder is the long-term project memory for Fractal Audio Switcher.

Use these files to keep future human and AI sessions aligned:

- `app-requirements/` - product goals, functional requirements, technical requirements, and acceptance criteria.
- `ai/` - compact context, handoff notes, decision log, and AI collaboration rules.
- `research/` - protocol findings, diagnostic observations, and external reference notes.
- `templates/` - repeatable formats for change requests and session handoffs.
- `build-and-publish.md` - build commands, reconstructed publish procedure, and verification checklist.

## Current Project Status

Status: initial build complete / validated functional build.

The workspace now contains a working production app under `src/FractalAudioSwitcher`.

The app runs as a Windows tray utility, detects Fractal Scape headset on/off state, switches Windows default render output, supports native text-only notifications, uses theme-aware tray icons, and includes a per-user `Start with Windows` toggle. The initial build stage is officially complete.

The old raw `reference/` folder has been removed after confirming the production source and solution do not depend on it. Important findings from the hypothesis/reference phase are retained in `docs/research/` and `docs/ai/`.

## Source Material

The original requirements were based on early hypothesis/reference material, now summarized in project docs:

- `docs/research/hid-protocol-notes.md`
- `docs/research/audio-switching-notes.md`
- `docs/ai/AI_CONTEXT.md`
- `docs/ai/SESSION_LOG.md`

## Maintenance Rules

- Update `ai/AI_CONTEXT.md` after major project direction changes.
- Update `ai/SESSION_LOG.md` at the end of meaningful work sessions.
- Update `ai/DECISIONS.md` whenever a durable decision is made.
- Treat the main headset detection and Core Audio switching path as validated. Do not redesign or substantially refactor it unless fixing a confirmed regression.
- Keep requirements separate from implementation details unless the detail affects user-visible behavior or a hard technical constraint.
