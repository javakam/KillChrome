using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using KillChrome.App;
using KillChrome.Core;

namespace KillChrome.UiRender
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            string outputPath = args.Length > 0 ? args[0] : "KillChrome-ui-render.png";

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var manager = new DoubaoBrowserManager(new FakeGateway());
            using (var form = new MainForm(manager))
            {
                form.ShowInTaskbar = false;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-20000, -20000);
                form.Show();
                Application.DoEvents();

                using (var bitmap = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine(outputPath);
            return 0;
        }

        private sealed class FakeGateway : IDoubaoProcessGateway
        {
            public int GetDoubaoProcessCount()
            {
                return 28;
            }

            public string LocateExecutablePath()
            {
                return @"D:\Program Files (x86)\Doubao\app\Doubao.exe";
            }

            public void StartExecutable(string executablePath)
            {
            }

            public int KillAllDoubaoProcesses()
            {
                return 28;
            }
        }
    }
}
