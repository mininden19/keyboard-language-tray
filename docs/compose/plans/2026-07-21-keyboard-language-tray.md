# Keyboard Language Tray Indicator Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use compose:subagent (recommended) or compose:execute to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A Windows system tray app that shows the current keyboard input language (EN/RU) with instant event-based updates and a right-click context menu to exit.

**Architecture:** C# .NET 8 WinForms app using COM interop with the Text Services Framework (TSF) for event-based language change detection. No polling — uses `ITfInputProcessorProfileActivationSink` to receive instant callbacks when the user switches input language.

**Tech Stack:** C#, .NET 8, WinForms, COM Interop (TSF)

## Global Constraints

- Platform: Windows only
- .NET 8 SDK required
- No external NuGet packages — pure .NET + COM interop
- Language display: "EN" or "RU" only

---

## File Structure

| File | Responsibility |
|------|----------------|
| `KeyboardIndicator.csproj` | Project file, .NET 8 WinForms |
| `Program.cs` | Entry point, runs the app |
| `LanguageIndicator.cs` | Main form: NotifyIcon, context menu, icon rendering |
| `LanguageDetector.cs` | TSF COM wrapper: registers sink, detects language changes |

---

### Task 1: Project Scaffold

**Covers:** None (setup)

**Files:**
- Create: `KeyboardIndicator.csproj`
- Create: `Program.cs`

- [ ] **Step 1: Create project file**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

- [ ] **Step 2: Create entry point**

```csharp
using System;
using System.Windows.Forms;

namespace KeyboardIndicator;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new LanguageIndicator());
    }
}
```

- [ ] **Step 3: Verify it builds**

Run: `dotnet build`
Expected: Build succeeded

---

### Task 2: Language Detector with TSF COM Interop

**Covers:** Event-based detection

**Files:**
- Create: `LanguageDetector.cs`

**Interfaces:**
- Consumes: None
- Produces: `LanguageDetector` class with `event Action<string> LanguageChanged` and `string CurrentLanguage` property

- [ ] **Step 1: Write the TSF COM interfaces and detector class**

```csharp
using System;
using System.Runtime.InteropServices;

namespace KeyboardIndicator;

[ComImport]
[Guid("743abd5f-f26d-48df-8cc5-238492419b64")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ITfInputProcessorProfileActivationSink
{
    [PreserveSig]
    int OnActivated(
        uint dwProfileType,
        uint langid,
        ref Guid clsid,
        ref Guid catid,
        [MarshalAs(UnmanagedType.LPStruct)] Guid guidProfile,
        IntPtr hkl,
        uint dwFlags);
}

[ComImport]
[Guid("aa80e901-2021-11d2-93e0-0060b067b86e")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ITfSource
{
    [PreserveSig]
    int AdviseSink(
        [MarshalAs(UnmanagedType.LPStruct)] Guid riid,
        [MarshalAs(UnmanagedType.IUnknown)] object punk,
        out uint pdwCookie);

    [PreserveSig]
    int UnadviseSink(uint dwCookie);
}

[ComImport]
[Guid("583f34d0-de25-11d2-afdd-00105a2799b5")]
class TfInputProcessorProfileManager { }

public class LanguageDetector : IDisposable
{
    private ITfInputProcessorProfileActivationSink? _sink;
    private uint _cookie;
    private bool _disposed;

    public string CurrentLanguage { get; private set; } = "EN";

    public event Action<string>? LanguageChanged;

    public void Start()
    {
        var manager = (ITfSource)new TfInputProcessorProfileManager();
        _sink = new LanguageChangeSink(this);
        manager.AdviseSink(
            typeof(ITfInputProcessorProfileActivationSink).GUID,
            _sink,
            out _cookie);
    }

    internal void OnLanguageChanged(uint langid)
    {
        string lang = langid switch
        {
            0x0409 => "EN",
            0x0419 => "RU",
            _ => $"0x{langid:X4}"
        };

        if (lang != CurrentLanguage)
        {
            CurrentLanguage = lang;
            LanguageChanged?.Invoke(lang);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        if (_sink != null)
        {
            try
            {
                var manager = (ITfSource)new TfInputProcessorProfileManager();
                manager.UnadviseSink(_cookie);
            }
            catch { }
        }
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}

internal class LanguageChangeSink : ITfInputProcessorProfileActivationSink
{
    private readonly LanguageDetector _detector;

    public LanguageChangeSink(LanguageDetector detector)
    {
        _detector = detector;
    }

    public int OnActivated(
        uint dwProfileType,
        uint langid,
        ref Guid clsid,
        ref Guid catid,
        Guid guidProfile,
        IntPtr hkl,
        uint dwFlags)
    {
        _detector.OnLanguageChanged(langid);
        return 0;
    }
}
```

- [ ] **Step 2: Verify it builds**

Run: `dotnet build`
Expected: Build succeeded

---

### Task 3: Language Indicator Tray App

**Covers:** System tray icon, context menu

**Files:**
- Create: `LanguageIndicator.cs`

**Interfaces:**
- Consumes: `LanguageDetector` (from Task 2)

- [ ] **Step 1: Write the tray indicator form**

```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KeyboardIndicator;

public class LanguageIndicator : Form
{
    private readonly NotifyIcon _trayIcon;
    private readonly LanguageDetector _detector;

    public LanguageIndicator()
    {
        _detector = new LanguageDetector();
        _detector.LanguageChanged += OnLanguageChanged;

        _trayIcon = new NotifyIcon
        {
            ContextMenuStrip = CreateContextMenu(),
            Visible = true
        };

        UpdateIcon(_detector.CurrentLanguage);
        _detector.Start();
    }

    private ContextMenuStrip CreateContextMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Exit", null, (_, _) =>
        {
            _detector.Dispose();
            _trayIcon.Visible = false;
            Application.Exit();
        });
        return menu;
    }

    private void OnLanguageChanged(string language)
    {
        if (InvokeRequired)
            Invoke(() => UpdateIcon(language));
        else
            UpdateIcon(language);
    }

    private void UpdateIcon(string language)
    {
        var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using (var brush = new SolidBrush(Color.Black))
            using (var font = new Font("Segoe UI", 12f, FontStyle.Bold))
            {
                var size = g.MeasureString(language, font);
                g.DrawString(language, font, brush,
                    (32 - size.Width) / 2,
                    (32 - size.Height) / 2);
            }
        }

        _trayIcon.Icon = Icon.FromHandle(bmp.GetHicon());
        _trayIcon.Text = $"Language: {language}";
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _detector.Dispose();
            _trayIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}
```

- [ ] **Step 2: Verify it builds**

Run: `dotnet build`
Expected: Build succeeded

---

### Task 4: End-to-End Verification

**Covers:** All

**Files:** None (verification only)

- [ ] **Step 1: Build and run the application**

Run: `dotnet run`
Expected: Tray icon appears showing current language

- [ ] **Step 2: Test language switching**

Action: Press Win+Space or Alt+Shift to switch between EN and RU
Expected: Tray icon text updates immediately

- [ ] **Step 3: Test context menu exit**

Action: Right-click tray icon → click Exit
Expected: Application closes cleanly

- [ ] **Step 4: Final commit**

```bash
git add -A
git commit -m "feat: keyboard language tray indicator with event-based detection"
```
