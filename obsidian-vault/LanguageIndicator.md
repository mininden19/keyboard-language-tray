---
tags:
  - ui
---

# LanguageIndicator (`LanguageIndicator.cs`)

The tray-UI half of the app: owns the `NotifyIcon` and renders the language text into a 32×32 icon.

Source: [`../LanguageIndicator.cs`](../LanguageIndicator.cs)

## Responsibilities

- Create a hidden background `Form` (never shown in taskbar or Alt+Tab).
- Own the tray `NotifyIcon` + "Exit" context menu.
- Render `"EN"` / `"RU"` as **white bold text on a black background**.
- Keep the tray tooltip in sync (`Language: EN`).

## Members

| Member | Kind | Description |
|---|---|---|
| `_trayIcon` | field | `NotifyIcon` — the tray presence |
| `_detector` | field | [[LanguageDetector]] instance |
| `_font` | field | `Segoe UI`, 12 pt, bold |
| `CreateContextMenu()` | method | Menu with "Exit" item |
| `OnLanguageChanged(lang)` | method | Event handler (marshals to UI thread via `Invoke`) |
| `UpdateIcon(lang)` | method | Draws bitmap → `GetHicon()` → set `Icon` + tooltip |
| `Dispose(bool)` | override | Cleans up detector + tray icon |

## Icon rendering pipeline

1. New 32×32 `Bitmap`, cleared to black.
2. `MeasureString` → center the label.
3. `DrawString` — white bold text.
4. `bmp.GetHicon()` → `_trayIcon.Icon = Icon.FromHandle(hIcon)`.
5. `DestroyIcon(hIcon)` frees the native handle (the .NET wrapper from `FromHandle` is not owned by the app).

```mermaid
flowchart LR
    A["UpdateIcon(lang)"] --> B["new Bitmap(32,32)"]
    B --> C["g.Clear(Black) + DrawString(White)"]
    C --> D["bmp.GetHicon()"]
    D --> E["_trayIcon.Icon = Icon.FromHandle"]
    E --> F["DestroyIcon(hIcon)"]
```

## Notes / gotchas

- `Icon.FromHandle` creates a new wrapper on every language switch; old wrappers are **not disposed** (minor leak — see [[Architecture#Known issues design notes|Known issues]]).
- `InvokeRequired`/`Invoke` guard is used so the handler is safe even if the event ever fires off the UI thread.

## Depends on

- [[LanguageDetector]] — event source
- `System.Windows.Forms` (`NotifyIcon`, `ContextMenuStrip`, `Bitmap`/`Graphics`)
- [[Program]] — creates this form
