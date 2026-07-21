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
        try
        {
            Application.Run(new LanguageIndicator());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Keyboard Indicator", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
