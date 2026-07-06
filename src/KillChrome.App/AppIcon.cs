using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace KillChrome.App
{
    public static class AppIcon
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public static Icon Create()
        {
            using (var bitmap = new Bitmap(32, 32))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var background = new SolidBrush(Color.FromArgb(40, 116, 240)))
            using (var inner = new SolidBrush(Color.White))
            using (var textBrush = new SolidBrush(Color.FromArgb(40, 116, 240)))
            using (var font = new Font("Microsoft YaHei UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);
                graphics.FillEllipse(background, 1, 1, 30, 30);
                graphics.FillEllipse(inner, 7, 7, 18, 18);

                var format = new StringFormat();
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                graphics.DrawString("豆", font, textBrush, new RectangleF(1, 2, 30, 28), format);
                format.Dispose();

                IntPtr handle = bitmap.GetHicon();
                try
                {
                    using (Icon icon = Icon.FromHandle(handle))
                    {
                        return (Icon)icon.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }
    }
}
