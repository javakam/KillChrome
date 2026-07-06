using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using KillChrome.Core;

namespace KillChrome.App
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            TryEnableDpiAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            using (SingleInstanceGuard singleInstance = SingleInstanceGuard.Acquire())
            {
                if (!singleInstance.IsPrimaryInstance)
                {
                    singleInstance.SignalExistingInstance();
                    return;
                }

                var manager = new DoubaoBrowserManager(new ProcessDoubaoGateway());
                Application.Run(new MainForm(manager, singleInstance.ShowMainWindowSignal));
            }
        }

        private static void TryEnableDpiAware()
        {
            try
            {
                SetProcessDPIAware();
            }
            catch
            {
            }
        }
    }
}
