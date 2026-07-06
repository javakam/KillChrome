using System;
using System.Collections.Generic;
using KillChrome.App;
using KillChrome.Core;

namespace KillChrome.Core.Tests
{
    internal static class Program
    {
        private static int _failures;

        private static int Main()
        {
            Run("GetStatus returns running status and process count", GetStatusReturnsRunningStatusAndProcessCount);
            Run("GetStatus returns stopped status", GetStatusReturnsStoppedStatus);
            Run("StartBrowser starts located executable", StartBrowserStartsLocatedExecutable);
            Run("StartBrowser reports missing executable", StartBrowserReportsMissingExecutable);
            Run("CrashBrowser kills all Doubao processes", CrashBrowserKillsAllProcesses);
            Run("AppText uses requested Chinese UI labels", AppTextUsesRequestedChineseUiLabels);
            Run("AppText exposes version and package date content", AppTextExposesVersionAndPackageDateContent);
            Run("About text contains only app metadata", AboutTextContainsOnlyAppMetadata);
            Run("About form exposes clickable GitHub link", AboutFormExposesClickableGithubLink);
            Run("AppIcon creates a tray icon", AppIconCreatesTrayIcon);
            Run("MainForm uses fixed compact size", MainFormUsesFixedCompactSize);
            Run("Main message uses short wrapped lines", MainMessageUsesShortWrappedLines);
            Run("MainForm does not use wrapping button layout", MainFormDoesNotUseWrappingButtonLayout);
            Run("MainForm buttons stay on one row", MainFormButtonsStayOnOneRow);
            Run("MainForm buttons center text", MainFormButtonsCenterText);
            Run("SingleInstanceGuard allows only one primary instance", SingleInstanceGuardAllowsOnlyOnePrimaryInstance);

            if (_failures > 0)
            {
                Console.Error.WriteLine(_failures + " test(s) failed.");
                return 1;
            }

            Console.WriteLine("All tests passed.");
            return 0;
        }

        private static void GetStatusReturnsRunningStatusAndProcessCount()
        {
            var gateway = new FakeGateway
            {
                ProcessCount = 3
            };
            var manager = new DoubaoBrowserManager(gateway);

            DoubaoBrowserStatus status = manager.GetStatus();

            AssertTrue(status.IsRunning, "Expected browser to be running.");
            AssertEqual(3, status.ProcessCount, "Expected process count to match gateway.");
            AssertEqual("运行中", status.DisplayText, "Expected Chinese running display text.");
        }

        private static void GetStatusReturnsStoppedStatus()
        {
            var gateway = new FakeGateway
            {
                ProcessCount = 0
            };
            var manager = new DoubaoBrowserManager(gateway);

            DoubaoBrowserStatus status = manager.GetStatus();

            AssertFalse(status.IsRunning, "Expected browser to be stopped.");
            AssertEqual(0, status.ProcessCount, "Expected zero process count.");
            AssertEqual("未运行", status.DisplayText, "Expected Chinese stopped display text.");
        }

        private static void StartBrowserStartsLocatedExecutable()
        {
            var gateway = new FakeGateway
            {
                LocatedExecutablePath = @"D:\Program Files (x86)\Doubao\app\Doubao.exe"
            };
            var manager = new DoubaoBrowserManager(gateway);

            OperationResult result = manager.StartBrowser();

            AssertTrue(result.Success, "Expected start operation to succeed.");
            AssertEqual(1, gateway.StartCalls.Count, "Expected exactly one start call.");
            AssertEqual(gateway.LocatedExecutablePath, gateway.StartCalls[0], "Expected located executable to be started.");
        }

        private static void StartBrowserReportsMissingExecutable()
        {
            var gateway = new FakeGateway
            {
                LocatedExecutablePath = null
            };
            var manager = new DoubaoBrowserManager(gateway);

            OperationResult result = manager.StartBrowser();

            AssertFalse(result.Success, "Expected start operation to fail.");
            AssertContains("没有找到豆包浏览器", result.Message, "Expected user-facing missing path message.");
            AssertEqual(0, gateway.StartCalls.Count, "Expected no start call when executable is missing.");
        }

        private static void CrashBrowserKillsAllProcesses()
        {
            var gateway = new FakeGateway
            {
                ProcessCount = 5
            };
            var manager = new DoubaoBrowserManager(gateway);

            OperationResult result = manager.CrashBrowser();

            AssertTrue(result.Success, "Expected crash operation to succeed.");
            AssertEqual(1, gateway.KillCalls, "Expected kill call.");
            AssertContains("已崩溃豆包浏览器", result.Message, "Expected user-facing crash message.");
        }

        private static void AppTextUsesRequestedChineseUiLabels()
        {
            AssertEqual("显示主界面", AppText.ShowMainWindow, "Expected tray show label.");
            AssertEqual("启动豆包浏览器", AppText.StartBrowser, "Expected start label.");
            AssertEqual("崩溃豆包浏览器", AppText.CrashBrowser, "Expected crash label.");
            AssertEqual("关于", AppText.About, "Expected about label.");
            AssertEqual("退出", AppText.Exit, "Expected exit label.");
            AssertEqual("最小化到托盘", AppText.MinimizeToTray, "Expected main form to minimize instead of exit.");
            AssertContains("未保存", AppText.WarningText, "Expected main warning text to include data-loss notice.");
        }

        private static void AppTextExposesVersionAndPackageDateContent()
        {
            AssertEqual("1.1.0", AppText.Version, "Expected current app version.");
            AssertContains("v1.1.0", AppText.WindowTitle, "Expected version in window title.");

            string about = AppText.CreateAboutBody(new DateTime(2026, 7, 6, 22, 30, 0));

            AssertContains("版本：v1.1.0", about, "Expected version in about text.");
            AssertContains("打包日期：2026-07-06 22:30", about, "Expected package date in about text.");
            AssertContains("作者：javakam", about, "Expected author in about text.");
            AssertContains("GitHub：https://github.com/javakam", about, "Expected GitHub address in about text.");
        }

        private static void AboutTextContainsOnlyAppMetadata()
        {
            string about = AppText.CreateAboutBody(new DateTime(2026, 7, 6, 22, 30, 0));

            AssertContains("版本：v1.1.0", about, "Expected version in about text.");
            AssertContains("打包日期：2026-07-06 22:30", about, "Expected package date in about text.");
            AssertContains("作者：javakam", about, "Expected author in about text.");
            AssertContains("GitHub：https://github.com/javakam", about, "Expected GitHub address in about text.");
            AssertFalse(about.Contains("这个工具做两件事"), "Expected no feature description in about text.");
            AssertFalse(about.Contains("所谓"), "Expected no implementation explanation in about text.");
            AssertFalse(about.Contains("付款"), "Expected no warning details in about text.");
            AssertFalse(about.Contains("恢复"), "Expected no recovery explanation in about text.");
        }

        private static void AboutFormExposesClickableGithubLink()
        {
            using (var form = new AboutForm(new DateTime(2026, 7, 6, 22, 30, 0)))
            {
                bool found = false;
                foreach (System.Windows.Forms.Control control in AllControls(form))
                {
                    var linkLabel = control as System.Windows.Forms.LinkLabel;
                    if (linkLabel != null)
                    {
                        found = true;
                        AssertEqual(AppText.GithubUrl, linkLabel.Text, "Expected GitHub URL to be displayed as the clickable link.");
                    }
                }

                AssertTrue(found, "Expected about form to contain a LinkLabel.");
            }
        }

        private static void AppIconCreatesTrayIcon()
        {
            using (System.Drawing.Icon icon = AppIcon.Create())
            {
                AssertTrue(icon != null, "Expected icon instance.");
                AssertEqual(32, icon.Width, "Expected tray icon width.");
                AssertEqual(32, icon.Height, "Expected tray icon height.");
            }
        }

        private static void MainFormUsesFixedCompactSize()
        {
            var manager = new DoubaoBrowserManager(new FakeGateway());
            using (var form = new MainForm(manager))
            {
                AssertFalse(form.MaximizeBox, "Expected maximize button to be disabled.");
                AssertEqual(System.Windows.Forms.FormBorderStyle.FixedSingle, form.FormBorderStyle, "Expected fixed single border.");
                AssertEqual(form.MinimumSize, form.MaximumSize, "Expected fixed size.");
                AssertTrue(form.Width <= 660, "Expected compact width.");
                AssertTrue(form.Height <= 430, "Expected compact height.");
            }
        }

        private static void MainMessageUsesShortWrappedLines()
        {
            AssertContains(Environment.NewLine, AppText.MainMessage, "Expected main message to contain an explicit line break.");
            string[] lines = AppText.MainMessage.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                AssertTrue(line.Length <= 24, "Expected every main message line to be short enough for the fixed panel. Line: " + line);
            }
        }

        private static void MainFormDoesNotUseWrappingButtonLayout()
        {
            var manager = new DoubaoBrowserManager(new FakeGateway());
            using (var form = new MainForm(manager))
            {
                foreach (System.Windows.Forms.Control control in AllControls(form))
                {
                    var flow = control as System.Windows.Forms.FlowLayoutPanel;
                    if (flow != null)
                    {
                        AssertFalse(flow.WrapContents, "Expected FlowLayoutPanel not to wrap controls.");
                    }
                }
            }
        }

        private static void MainFormButtonsCenterText()
        {
            var manager = new DoubaoBrowserManager(new FakeGateway());
            using (var form = new MainForm(manager))
            {
                foreach (System.Windows.Forms.Control control in AllControls(form))
                {
                    var button = control as System.Windows.Forms.Button;
                    if (button != null)
                    {
                        AssertEqual(System.Drawing.ContentAlignment.MiddleCenter, button.TextAlign, "Expected button text to be centered: " + button.Text);
                        AssertTrue(button.Height >= 40, "Expected enough button height for centered text: " + button.Text);
                    }
                }
            }
        }

        private static void SingleInstanceGuardAllowsOnlyOnePrimaryInstance()
        {
            string suffix = Guid.NewGuid().ToString("N");
            string mutexName = @"Local\KillChrome.Tests.SingleInstance." + suffix;
            string signalName = @"Local\KillChrome.Tests.ShowMainWindow." + suffix;

            using (SingleInstanceGuard first = SingleInstanceGuard.Acquire(mutexName, signalName))
            {
                AssertTrue(first.IsPrimaryInstance, "Expected first guard to own the primary instance.");
                AssertTrue(first.ShowMainWindowSignal != null, "Expected primary instance to own a signal handle.");

                using (SingleInstanceGuard second = SingleInstanceGuard.Acquire(mutexName, signalName))
                {
                    AssertFalse(second.IsPrimaryInstance, "Expected second guard to detect existing instance.");
                    second.SignalExistingInstance();
                    AssertTrue(first.ShowMainWindowSignal.WaitOne(1000), "Expected second guard to signal first instance.");
                }
            }
        }

        private static void MainFormButtonsStayOnOneRow()
        {
            var manager = new DoubaoBrowserManager(new FakeGateway());
            using (var form = new MainForm(manager))
            {
                form.ShowInTaskbar = false;
                form.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
                form.Location = new System.Drawing.Point(-20000, -20000);
                form.Show();
                System.Windows.Forms.Application.DoEvents();

                var buttons = new List<System.Windows.Forms.Button>();
                foreach (System.Windows.Forms.Control control in AllControls(form))
                {
                    var button = control as System.Windows.Forms.Button;
                    if (button != null)
                    {
                        buttons.Add(button);
                    }
                }

                AssertEqual(4, buttons.Count, "Expected four main buttons.");
                int expectedTop = buttons[0].Top;
                System.Windows.Forms.Control parent = buttons[0].Parent;
                foreach (System.Windows.Forms.Button button in buttons)
                {
                    AssertEqual(parent, button.Parent, "Expected all buttons to share one parent.");
                    AssertEqual(expectedTop, button.Top, "Expected all buttons to stay on one row.");
                    AssertTrue(button.Right <= parent.ClientSize.Width, "Expected button to fit inside button panel: " + button.Text);
                    AssertTrue(button.Height >= 32, "Expected usable button height: " + button.Text);
                }
            }
        }

        private static IEnumerable<System.Windows.Forms.Control> AllControls(System.Windows.Forms.Control root)
        {
            foreach (System.Windows.Forms.Control child in root.Controls)
            {
                yield return child;
                foreach (System.Windows.Forms.Control nested in AllControls(child))
                {
                    yield return nested;
                }
            }
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                Console.WriteLine("PASS " + name);
            }
            catch (Exception ex)
            {
                _failures++;
                Console.Error.WriteLine("FAIL " + name);
                Console.Error.WriteLine(ex.Message);
            }
        }

        private static void AssertTrue(bool value, string message)
        {
            if (!value)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void AssertFalse(bool value, string message)
        {
            if (value)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void AssertEqual<T>(T expected, T actual, string message)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new InvalidOperationException(message + " Expected: " + expected + "; Actual: " + actual);
            }
        }

        private static void AssertContains(string expectedSubstring, string actual, string message)
        {
            if (actual == null || actual.IndexOf(expectedSubstring, StringComparison.Ordinal) < 0)
            {
                throw new InvalidOperationException(message + " Expected substring: " + expectedSubstring + "; Actual: " + actual);
            }
        }
    }

    internal sealed class FakeGateway : IDoubaoProcessGateway
    {
        public int ProcessCount { get; set; }
        public string LocatedExecutablePath { get; set; }
        public List<string> StartCalls { get; private set; }
        public int KillCalls { get; set; }

        public FakeGateway()
        {
            StartCalls = new List<string>();
        }

        public int GetDoubaoProcessCount()
        {
            return ProcessCount;
        }

        public string LocateExecutablePath()
        {
            return LocatedExecutablePath;
        }

        public void StartExecutable(string executablePath)
        {
            StartCalls.Add(executablePath);
        }

        public int KillAllDoubaoProcesses()
        {
            KillCalls++;
            return ProcessCount;
        }
    }
}
