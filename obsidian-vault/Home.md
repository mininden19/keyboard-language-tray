---
tags:
  - home
  - keyboard-indicator
---

# Keyboard Language Tray Indicator — Code Map

> Lightweight Windows system-tray app that shows the current keyboard input language (EN/RU).
> Open the repository root (or this folder) in **Obsidian** as a vault — the `[[links]]` and Mermaid diagrams render natively.

## Quick Map

| # | File | Role | Note |
|---|------|------|------|
| 1 | `Program.cs` | Entry point, starts the app | [[Program]] |
| 2 | `LanguageIndicator.cs` | Tray icon + UI wiring | [[LanguageIndicator]] |
| 3 | `LanguageDetector.cs` | Language detection core (polling) | [[LanguageDetector]] |
| 4 | `KeyboardIndicator.csproj` | Project / build configuration | [[KeyboardIndicator.csproj]] |

## Component Graph

```mermaid
flowchart TD
    P["Program.cs<br/>Main()"] -->|creates & runs| LI["LanguageIndicator.cs<br/>NotifyIcon + icon rendering"]
    LI -->|creates & subscribes| LD["LanguageDetector.cs<br/>200 ms polling"]
    LD -->|LanguageChanged event| LI
    LD -->|P/Invoke| U["user32.dll<br/>GetForegroundWindow / GetKeyboardLayout"]
    LI -->|Icon + tooltip| T["System Tray"]
```

## Where to start

- [[Architecture]] — full data flow, sequence & class diagrams
- [[LanguageDetector]] — the detection core (how it knows the language)
- [[LanguageIndicator]] — the UI layer (how it shows it)
- [[Glossary]] — terms used in this codebase
- [README](../README.md) — install & build instructions
