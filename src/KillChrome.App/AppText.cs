using System;

namespace KillChrome.App
{
    public static class AppText
    {
        public const string AppName = "KillChrome";
        public const string Version = "1.1.0";
        public const string WindowTitle = "KillChrome v1.1.0 - 豆包浏览器管理器";
        public const string ShowMainWindow = "显示主界面";
        public const string StartBrowser = "启动豆包浏览器";
        public const string CrashBrowser = "崩溃豆包浏览器";
        public const string About = "关于";
        public const string MinimizeToTray = "最小化到托盘";
        public const string Exit = "退出";
        public const string StatusPrefix = "状态：";
        public const string ProcessCountPrefix = "进程数：";
        public const string HelpTitle = "关于 KillChrome";
        public const string GithubUrl = "https://github.com/javakam";
        public static readonly string WarningText =
            "崩溃会直接结束豆包浏览器进程。" + Environment.NewLine +
            "未保存内容可能丢，谨慎使用。";
        public static readonly string MainMessage =
            "关闭窗口会收起到托盘。" + Environment.NewLine +
            "退出请在托盘右键菜单里点“退出”。";

        public static string CreateAboutBody(DateTime packageDate)
        {
            return
                "版本：v" + Version + Environment.NewLine +
                "打包日期：" + packageDate.ToString("yyyy-MM-dd HH:mm") + Environment.NewLine +
                "作者：javakam" + Environment.NewLine +
                "GitHub：" + GithubUrl;
        }
    }
}
