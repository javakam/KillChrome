using System;
using System.Drawing;
using KillChrome.App;

namespace KillChrome.IconBuild
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length != 1)
            {
                Console.Error.WriteLine("Usage: KillChrome.IconBuild.exe <output.ico>");
                return 1;
            }

            using (Icon icon = AppIcon.Create())
            using (var stream = System.IO.File.Create(args[0]))
            {
                icon.Save(stream);
            }

            return 0;
        }
    }
}
