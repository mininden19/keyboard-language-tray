---
tags:
  - core
---

# LanguageDetector (`LanguageDetector.cs`)

Detects the active keyboard layout of the **foreground window** by polling.

Source: [`../LanguageDetector.cs`](../LanguageDetector.cs)

## Responsibilities

- Sample the current input language every 200 ms (`System.Windows.Forms.Timer`).
- Raise `LanguageChanged` only when the language actually changed.
- Map LANGID → human-readable label.

## Public surface

| Member | Kind | Description |
|---|---|---|
| `CurrentLanguage` | property | Last detected label (`"EN"`, `"RU"`, or `0xXXXX`) |
| `LanguageChanged` | event | `Action<string>` fired when the language changes |
| `Start()` | method | Immediate first sample + start the timer |
| `Dispose()` | method | Stop + dispose the timer (implements `IDisposable`) |

## How detection works

Full story: [[Architecture#Data flow how a language switch reaches the tray|Data flow in Architecture]]

```mermaid
flowchart LR
    A[GetForegroundWindow] --> B[GetWindowThreadProcessId]
    B --> C[GetKeyboardLayout threadId]
    C --> D["HKL low 16 bits = LANGID"]
    D --> E{changed since<br/>last poll?}
    E -- yes --> F[map label + fire LanguageChanged]
    E -- no --> A
    F --> A
```

## P/Invoke imports (user32.dll)

| Function | Purpose |
|---|---|
| `GetForegroundWindow()` | Handle of the active window |
| `GetWindowThreadProcessId(hWnd, out pid)` | Thread that owns the window |
| `GetKeyboardLayout(threadId)` | Layout handle of that thread |

## Language ID map

| LANGID (hex) | Label | Layout |
|---|---|---|
| `0x0409` | `EN` | English (US) |
| `0x0419` | `RU` | Russian |
| anything else | `0x{langid:X4}` | fallback (raw hex) |

## Edge cases handled

- No foreground window (`IntPtr.Zero`) → skip.
- `threadId == 0` → skip.
- `GetKeyboardLayout` returns zero → skip.

## Used by

- [[LanguageIndicator]] — subscribes to `LanguageChanged`, calls `Start()`.
- [[Architecture]] — see full sequence diagram.
