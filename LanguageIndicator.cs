using System;
using System.Drawing;
using System.Windows.Forms;

namespace KeyboardIndicator;

public class LanguageIndicator : Form
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr handle);

    private readonly NotifyIcon _trayIcon;
    private readonly LanguageDetector _detector;
    private readonly Font _font = new("Segoe UI", 12f, FontStyle.Bold);

    public LanguageIndicator()
    {
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        Visible = false;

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
        try
        {
            if (InvokeRequired)
                Invoke(() => UpdateIcon(language));
            else
                UpdateIcon(language);
        }
        catch (ObjectDisposedException) { }
    }

    private void UpdateIcon(string language)
    {
        var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Black);

            using (var brush = new SolidBrush(Color.White))
            {
                var size = g.MeasureString(language, _font);
                g.DrawString(language, _font, brush,
                    (32 - size.Width) / 2,
                    (32 - size.Height) / 2);
            }
        }

        var hIcon = bmp.GetHicon();
        if (hIcon != IntPtr.Zero)
        {
            _trayIcon.Icon = Icon.FromHandle(hIcon);
            _trayIcon.Text = $"Language: {language}";
            DestroyIcon(hIcon);
        }
        bmp.Dispose();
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
