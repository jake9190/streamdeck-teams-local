# Changelog

All notable changes to this project are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Added
- Raise/Lower Hand now works when Teams nests it inside the React menu. The plugin tries
  the pinned toolbar control first, then the nested React command, and finally activates
  Teams and sends `Ctrl+K` if UI Automation exposes neither control. Existing per-key
  focus restoration applies to the menu and keyboard fallback paths.

## [1.2.1] - 2026-06-25

### Added
- Mute, camera and **Select Audio Device** now work on the Teams "Meeting join"
  (pre-join) screen. The screen is detected structurally by its "Join now" button, so it
  is recognised even when the window title shows only the meeting subject. The pre-join
  mic/camera switches are toggled via focused UI Automation, and the device pickers are
  opened, selected and closed with a real click (focus is taken only on this screen).

## [1.2.0] - 2026-06-25

### Added
- **Select Audio Device** action: switch the meeting microphone and/or speaker to a
  pre-selected device. The Property Inspector auto-populates mic/speaker dropdowns from the
  active Windows audio endpoints (each defaulting to "leave unchanged"), and a Button icon
  setting renders the key as a speaker, a headset, or both.

### Changed
- Mute, camera, raise-hand, share and leave now actuate via the focus-free MSAA default
  action (`LegacyIAccessible.DoDefaultAction`), so pressing them no longer steals focus or
  brings Teams to the foreground.

### Fixed
- Raise-hand state now syncs both ways: it is read from the self-video tile (which reports
  "Hand raised") instead of the raise-hand button, whose Name never changes. Raising or
  lowering your hand in Teams now updates the key.

## [1.1.2] - 2026-06-24

### Fixed
- Reaction keys now show their own glyph (thumbs-up, heart, applause, laugh, surprised)
  when dimmed/disabled, instead of all showing a generic gray smiley.

## [1.1.1] - 2026-06-24

### Fixed
- Reaction responsiveness regression: removed an expensive full-desktop UI Automation
  search that ran on every reaction press (the rapid-repeat "fast path"). Reactions are
  snappy again.
- Focus restoration re-activates the window that actually had focus, not the topmost
  z-order window (which could be an always-on-top widget).
- Window-order restoration no longer makes normal windows always-on-top: always-on-top
  windows are excluded from the reorder so the `SetWindowPos` topmost flag can't cascade.

### Changed
- Focus restoration now restores the **exact window z-order** that was in place before
  the press (not just the previously focused window), when the per-key setting is on,
  including when focus has already returned to the user's window.

## [1.1.0] - 2026-06-24

### Added
- Self-contained publishing: the .NET runtime is bundled, so **end users no longer
  need the .NET Desktop Runtime installed**.
- Per-key **"Restore previous window after pressing"** setting in the Property
  Inspector (defaults to on), so focus restoration can be turned off per button.
- `build/package.ps1` now produces **both** a self-contained
  (`*.streamDeckPlugin`) and a framework-dependent (`*-runtime-required.streamDeckPlugin`)
  artifact; `build.ps1` gained a `-SelfContained` switch.

### Changed
- The Surprised reaction icon is now an open-mouthed "wow" face instead of X-eyes.
- Reactions can be pressed rapidly in a row: the reaction flyout is kept open across a
  burst of presses and closed shortly after the last one, so repeats reuse the open
  flyout instead of reopening each time. Reactions also skip the post-press
  confirmation polls to keep UI Automation free during bursts.

## [1.0.0] - 2026-06-24

### Added
- Native C# (`net8.0-windows`) Stream Deck plugin driving the new Microsoft Teams
  client via in-process Windows UI Automation.
- Actions: Mute/Unmute, Camera On/Off, Raise/Lower Hand, Share Screen, Leave Meeting,
  and five reactions (Like, Love, Applause, Laugh, Surprised).
- Live state icons with a modern flat design rendered as SVG.
- Optimistic key updates on press, with fast confirmation polls.
- Debounced state polling that preserves last-known state across transient UI
  Automation failures (no more "offline" flicker mid-meeting).
- Reaction flyout auto-closes after a reaction is sent.
- Focus restoration: returns focus to the previously active window if Teams steals it.
- Cached UI Automation control elements for faster polls and presses.
- `build.ps1` / `deploy.ps1` tooling and project documentation.
- GitHub Actions **CI** workflow (build + artifact on every push) and **Release**
  workflow that packages a `.streamDeckPlugin` on `v*.*.*` tags.
- `build/package.ps1` to produce `.streamDeckPlugin` + `.zip` distributables.
