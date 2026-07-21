using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KeyboardIndicator;

public class LanguageIndicator : Form
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr handle);

    private readonly NotifyIcon _trayIcon;
    private readonly LanguageDetector _detector;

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

        var hIcon = bmp.GetHicon();
        _trayIcon.Icon = Icon.FromHandle(hIcon);
        _trayIcon.Text = $"Language: {language}";
        bmp.Dispose();
        DestroyIcon(hIcon);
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
