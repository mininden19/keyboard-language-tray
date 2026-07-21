# Keyboard Language Tray Indicator

A lightweight Windows system tray application that shows your current keyboard input language (EN/RU).

## Features

- System tray icon showing current language
- Instant language switch detection
- White text on black background
- Right-click to exit

## Install

1. Download `KeyboardIndicator.exe` from [Releases](https://github.com/mininden19/keyboard-language-tray/releases)
2. Run the exe - tray icon appears showing your current language
3. Right-click tray icon → Exit to close

## Requirements

- Windows 10/11
- .NET 8 runtime ([download](https://dotnet.microsoft.com/download/dotnet/8.0))

## Build from Source

```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o publish
```

## License

MIT
