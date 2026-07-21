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
