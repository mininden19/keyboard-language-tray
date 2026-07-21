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
