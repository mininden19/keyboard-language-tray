---
tags:
  - architecture
---

# Architecture

## Data flow (how a language switch reaches the tray)

1. User switches input language (Alt+Shift / Win+Space).
2. The foreground window's thread gets a new input layout (`HKL`).
3. [[LanguageDetector]] polls every **200 ms** via [[LanguageDetector#GetActiveLanguageId|GetActiveLanguageId()]]:
   `GetForegroundWindow()` → `GetWindowThreadProcessId()` → `GetKeyboardLayout(threadId)`.
4. Low 16 bits of the HKL = **LANGID**, mapped: `0x0409` → `EN`, `0x0419` → `RU`, anything else → hex string.
5. If the id changed since the last poll, the `LanguageChanged` event fires.
6. [[LanguageIndicator#OnLanguageChanged|OnLanguageChanged]] redraws the tray icon (white text on black 32×32 bitmap).

## Sequence diagram

```mermaid
sequenceDiagram
    participant OS as Windows (user32.dll)
    participant LD as LanguageDetector
    participant LI as LanguageIndicator
    participant Tray as NotifyIcon (tray)

    loop every 200 ms (Timer.Tick)
        OS->>LD: GetKeyboardLayout(fgWindowThreadId)
        LD->>LD: map LANGID → "EN" / "RU"
        alt language changed
            LD-->>LI: LanguageChanged(lang)
            LI->>LI: UpdateIcon(lang) — draw 32×32 bitmap
            LI->>Tray: Icon = Icon.FromHandle(hIcon)
        end
    end
```

## Class diagram

```mermaid
classDiagram
    class Program {
        +Main() void
    }
    class LanguageIndicator {
        -NotifyIcon _trayIcon
        -LanguageDetector _detector
        -Font _font
        -CreateContextMenu() ContextMenuStrip
        -OnLanguageChanged(lang) void
        -UpdateIcon(lang) void
    }
    class LanguageDetector {
        -Timer _timer
        -uint _lastLangId
        +string CurrentLanguage
        +event Action~string~ LanguageChanged
        +Start() void
        -UpdateLanguage() void
        -GetActiveLanguageId() uint
    }
    class NotifyIcon
    class user32 {
        GetForegroundWindow()
        GetWindowThreadProcessId()
        GetKeyboardLayout()
    }
    Program --> LanguageIndicator : creates & runs
    LanguageIndicator --> LanguageDetector : creates & subscribes
    LanguageDetector ..> LanguageIndicator : raises LanguageChanged
    LanguageIndicator --> NotifyIcon : owns
    LanguageDetector ..> user32 : P/Invoke
```

## App lifecycle

1. `Program.Main` (`[STAThread]`) → `Application.Run(new LanguageIndicator())` — the WinForms message loop.
2. `LanguageIndicator` ctor: hides the window, creates the [[LanguageDetector]], subscribes to `LanguageChanged`, creates the `NotifyIcon` + "Exit" menu, draws the initial icon, calls `Start()`.
3. Detector samples once immediately, then polls every 200 ms.
4. Menu "Exit" → dispose detector, hide icon, `Application.Exit()`.

## Known issues / design notes

- Old `Icon` wrappers from `Icon.FromHandle` are never disposed on repeated switches (minor leak of wrapper objects; the native handles are freed via `DestroyIcon`).
- Unsupported layouts show the raw hex LANGID (e.g. `0x0407` = German).
- Polling instead of a `WM_INPUTLANGCHANGE` hook → simpler, no window hook, negligible CPU cost.

## Related

- [[Home]] · [[LanguageDetector]] · [[LanguageIndicator]] · [[Glossary]]
