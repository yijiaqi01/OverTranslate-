# Pointer-leave auto-close enhancement

Status: implemented in source; interactive R5 acceptance pending.

## User problem
After a screenshot-translation capture is completed, the user wants the capture UI to close automatically after the pointer leaves the translation/capture UI, without clicking the close button.

## Intended behavior
- Add a dedicated setting; do not reuse `Capture.CloseAfterCopy` (that setting closes only after the Screenshot button copies an image).
- Default: enabled in this customized fork; the toolbar setting can turn it off.
- Default delay: 200 ms (Capture.AutoCloseDelayMs in settings, adjustable from 0.1 to 5 seconds in 0.1-second increments via the toolbar menu).
- Start the countdown only when the capture UI is in a completed/idle state.
- Treat the capture toolbar and translation overlay as one logical hover region. Moving between them must not trigger closure.
- Cancel the countdown immediately when the pointer re-enters either surface.
- Never close while OCR/translation is running, while a menu/popup is open, or while the user is interacting with controls.
- Close through the existing capture-session teardown path so timers, hotkeys, speech, and windows are cleaned up consistently.
- Persist settings through the existing settings service and expose localized controls in the capture toolbar settings menu.

## Implementation notes
Relevant existing code:
- `src/OverTranslate/Models/CaptureSettings.cs`
- `src/OverTranslate/Services/SettingsService.cs`
- `src/OverTranslate/Views/Capture/ToolbarWindow.xaml(.cs)`
- `src/OverTranslate/Views/MainWindow.xaml.cs`
- `src/OverTranslate/Views/Overlay/OverlayWindow.xaml(.cs)`

Existing `CloseAfterCopy` is not the requested behavior: it is invoked only after the Screenshot action copies an image to the clipboard.

## Acceptance tests
1. Feature off: current behavior is unchanged.
2. Feature on: after translation is complete, leaving the combined capture/toolbar/translation surface closes after the configured delay.
3. Moving from the translation overlay to the toolbar does not close the session.
4. Re-entering before timeout cancels closure.
5. Translation/OCR in progress cannot be closed by this timer.
6. Opening a toolbar popup/menu pauses or cancels the countdown.
7. Closing uses the normal session teardown and leaves no orphan windows, timers, or hotkeys.
8. Existing settings files without the new properties load with safe defaults.
9. Simplified Chinese, Traditional Chinese, and English resource dictionaries remain key-parity compatible.
