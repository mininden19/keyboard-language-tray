---
tags:
  - reference
---

# Glossary

| Term | Meaning |
|---|---|
| **HKL** | Handle to a keyboard layout, returned by `GetKeyboardLayout`. Low 16 bits = LANGID. |
| **LANGID** | Windows language identifier, e.g. `0x0409` = en-US, `0x0419` = ru-RU. |
| **P/Invoke** | Calling native Win32 (`user32.dll`) from C# via `DllImport`. |
| **NotifyIcon** | WinForms component that puts an icon in the system tray. |
| **STAThread** | Single-Threaded Apartment — required for the WinForms UI thread. |
| **Timer** | `System.Windows.Forms.Timer` — ticks on the UI thread. |
| **LANGID fallback** | Unknown layouts show as raw hex (e.g. `0x0407` = German); the app only maps EN and RU. |

## See also

- [[Architecture]]
- [[LanguageDetector]]
- [[LanguageIndicator]]
- [[Home]]
