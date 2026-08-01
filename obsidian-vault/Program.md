---
tags:
  - entrypoint
---

# Program (`Program.cs`)

Entry point of the application.

Source: [`../Program.cs`](../Program.cs)

## What it does

1. `Application.EnableVisualStyles()` + `SetCompatibleTextRenderingDefault(false)` — standard WinForms bootstrap.
2. `Application.Run(new LanguageIndicator())` — the message loop lives here.
3. Unhandled exceptions → `MessageBox` with the error instead of a silent crash.

## Why `[STAThread]`

Required on the entry point for WinForms — the UI thread must run in a single-threaded apartment (COM/UI).

## Flow

```mermaid
flowchart LR
    A["Main() [STAThread]"] --> B["WinForms bootstrap"]
    B --> C["new LanguageIndicator()"]
    C --> D["Application.Run = message loop"]
    D --> E["Exit menu → Application.Exit()"]
```

## Related

- [[LanguageIndicator]] — the form the app runs
- [[KeyboardIndicator.csproj]] — build configuration
