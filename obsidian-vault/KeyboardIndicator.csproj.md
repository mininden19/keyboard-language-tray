---
tags:
  - build
---

# KeyboardIndicator.csproj

Project file / build configuration.

Source: [`../KeyboardIndicator.csproj`](../KeyboardIndicator.csproj)

## Settings

| Property | Value | Meaning |
|---|---|---|
| `OutputType` | `WinExe` | Windows GUI app (no console window) |
| `TargetFramework` | `net8.0-windows` | .NET 8 with Windows-only APIs available |
| `UseWindowsForms` | `true` | WinForms references enabled |
| `Nullable` | `enable` | Nullable reference types on |
| `InvariantGlobalization` | `true` | No ICU/globalization data needed (LANGIDs are plain numbers) |

## Build / publish (from README)

```bash
dotnet publish -c Release -r win-x64 --self-contained false -P:PublishSingleFile=true -o publish
```

## Related

- [[Program]] — entry point
- [[Home]] — full code map
