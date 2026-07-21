using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KeyboardIndicator;

public class LanguageDetector : IDisposable
{
    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll")]
    static extern IntPtr GetKeyboardLayout(uint idThread);

    private readonly System.Windows.Forms.Timer _timer;
    private bool _disposed;

    public string CurrentLanguage { get; private set; } = "EN";

    public event Action<string>? LanguageChanged;

    public LanguageDetector()
    {
        _timer = new System.Windows.Forms.Timer { Interval = 200 };
        _timer.Tick += OnTick;
    }

    public void Start()
    {
        UpdateLanguage();
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        UpdateLanguage();
    }

    private void UpdateLanguage()
    {
        uint langid = GetActiveLanguageId();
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

    private static uint GetActiveLanguageId()
    {
        IntPtr hwnd = GetForegroundWindow();
        uint threadId = GetWindowThreadProcessId(hwnd, out _);
        IntPtr layout = GetKeyboardLayout(threadId);
        return (uint)((long)layout & 0xFFFF);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _timer.Stop();
        _timer.Dispose();
        _disposed = true;
    }
}
