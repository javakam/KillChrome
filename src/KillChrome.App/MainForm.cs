using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using KillChrome.Core;

namespace KillChrome.App
{
    public sealed class MainForm : Form
    {
        private readonly DoubaoBrowserManager _manager;
        private readonly NotifyIcon _notifyIcon;
        private readonly ContextMenuStrip _trayMenu;
        private readonly ToolStripMenuItem _trayStatusItem;
        private readonly Label _statusValueLabel;
        private readonly Label _processCountValueLabel;
        private readonly Label _messageLabel;
        private readonly Icon _appIcon;
        private readonly Image _warningImage;
        private readonly System.Windows.Forms.Timer _statusTimer;
        private readonly EventWaitHandle _showSignal;
        private readonly RegisteredWaitHandle _registeredShowSignal;
        private bool _exitRequested;

        public MainForm(DoubaoBrowserManager manager)
            : this(manager, null)
        {
        }

        public MainForm(DoubaoBrowserManager manager, EventWaitHandle showSignal)
        {
            if (manager == null)
            {
                throw new ArgumentNullException("manager");
            }

            _manager = manager;
            _showSignal = showSignal;

            Text = AppText.WindowTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size fixedSize = new Size(640, 420);
            MinimumSize = fixedSize;
            MaximumSize = fixedSize;
            Size = fixedSize;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            BackColor = Color.FromArgb(246, 248, 251);
            AutoScaleMode = AutoScaleMode.Font;
            FormClosing += MainForm_FormClosing;

            _statusValueLabel = CreateValueLabel();
            _processCountValueLabel = CreateValueLabel();
            _messageLabel = CreateMessageLabel();
            _appIcon = AppIcon.Create();
            _warningImage = SystemIcons.Warning.ToBitmap();
            Icon = _appIcon;

            Controls.Add(CreateMainLayout());

            _trayStatusItem = new ToolStripMenuItem();
            _trayStatusItem.Enabled = false;

            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add(_trayStatusItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(AppText.ShowMainWindow, null, delegate { ShowMainWindow(); });
            _trayMenu.Items.Add(AppText.StartBrowser, null, delegate { StartBrowser(); });
            _trayMenu.Items.Add(AppText.CrashBrowser, null, delegate { CrashBrowser(); });
            _trayMenu.Items.Add(AppText.About, null, delegate { ShowAbout(); });
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(AppText.Exit, null, delegate { ExitApplication(); });

            _notifyIcon = new NotifyIcon();
            _notifyIcon.Icon = _appIcon;
            _notifyIcon.ContextMenuStrip = _trayMenu;
            _notifyIcon.Visible = true;
            _notifyIcon.DoubleClick += delegate { ShowMainWindow(); };

            _statusTimer = new System.Windows.Forms.Timer();
            _statusTimer.Interval = 2000;
            _statusTimer.Tick += delegate { RefreshStatus(); };
            _statusTimer.Start();

            if (_showSignal != null)
            {
                _registeredShowSignal = ThreadPool.RegisterWaitForSingleObject(
                    _showSignal,
                    delegate { BeginInvoke(new MethodInvoker(ShowMainWindow)); },
                    null,
                    -1,
                    false);
            }

            RefreshStatus();
        }

        private Control CreateMainLayout()
        {
            var root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(24);
            root.ColumnCount = 1;
            root.RowCount = 4;
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            root.Controls.Add(CreateStatusPanel(), 0, 0);
            root.Controls.Add(CreateWarningPanel(), 0, 1);
            root.Controls.Add(_messageLabel, 0, 2);
            root.Controls.Add(CreateButtonPanel(), 0, 3);
            return root;
        }

        private Control CreateStatusPanel()
        {
            var outer = new Panel();
            outer.BackColor = Color.White;
            outer.BorderStyle = BorderStyle.FixedSingle;
            outer.Dock = DockStyle.Top;
            outer.Height = 122;
            outer.Margin = new Padding(0, 0, 0, 14);
            outer.Padding = new Padding(18, 16, 18, 12);

            var panel = new TableLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.ColumnCount = 2;
            panel.RowCount = 2;
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            panel.Controls.Add(CreateKeyLabel(AppText.StatusPrefix), 0, 0);
            panel.Controls.Add(_statusValueLabel, 1, 0);
            panel.Controls.Add(CreateKeyLabel(AppText.ProcessCountPrefix), 0, 1);
            panel.Controls.Add(_processCountValueLabel, 1, 1);
            outer.Controls.Add(panel);
            return outer;
        }

        private Control CreateWarningPanel()
        {
            var panel = new TableLayoutPanel();
            panel.BackColor = Color.FromArgb(255, 247, 224);
            panel.Dock = DockStyle.Top;
            panel.Height = 86;
            panel.Margin = new Padding(0, 0, 0, 18);
            panel.Padding = new Padding(12, 10, 12, 10);
            panel.ColumnCount = 2;
            panel.RowCount = 1;
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var icon = new PictureBox();
            icon.Image = _warningImage;
            icon.SizeMode = PictureBoxSizeMode.CenterImage;
            icon.Size = new Size(36, 36);
            icon.Margin = new Padding(0, 2, 12, 0);

            var label = new Label();
            label.AutoSize = false;
            label.Dock = DockStyle.Fill;
            label.Font = new Font(Font.FontFamily, 11F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(125, 82, 0);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Text = AppText.WarningText;

            panel.Controls.Add(icon, 0, 0);
            panel.Controls.Add(label, 1, 0);
            return panel;
        }

        private Control CreateButtonPanel()
        {
            var panel = new TableLayoutPanel();
            panel.Dock = DockStyle.Top;
            panel.Height = 48;
            panel.ColumnCount = 4;
            panel.RowCount = 1;
            panel.Padding = new Padding(0, 8, 0, 0);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            panel.Controls.Add(CreateButton(AppText.StartBrowser, delegate { StartBrowser(); }, false), 0, 0);
            panel.Controls.Add(CreateButton(AppText.CrashBrowser, delegate { CrashBrowser(); }, false), 1, 0);
            panel.Controls.Add(CreateButton(AppText.About, delegate { ShowAbout(); }, false), 2, 0);
            panel.Controls.Add(CreateButton(AppText.MinimizeToTray, delegate { HideToTray(); }, true), 3, 0);
            return panel;
        }

        private static Label CreateKeyLabel(string text)
        {
            var label = new Label();
            label.AutoSize = true;
            label.Text = text;
            label.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            label.ForeColor = Color.FromArgb(66, 66, 66);
            label.Margin = new Padding(0, 0, 18, 14);
            return label;
        }

        private static Label CreateValueLabel()
        {
            var label = new Label();
            label.AutoSize = true;
            label.Font = new Font("Microsoft YaHei UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            label.Margin = new Padding(0, 0, 0, 14);
            return label;
        }

        private static Label CreateMessageLabel()
        {
            var label = new Label();
            label.AutoSize = false;
            label.Dock = DockStyle.Top;
            label.Height = 48;
            label.TextAlign = ContentAlignment.TopLeft;
            label.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            label.ForeColor = Color.FromArgb(78, 86, 96);
            label.Padding = new Padding(2, 2, 2, 2);
            label.Text = AppText.MainMessage;
            return label;
        }

        private static Button CreateButton(string text, EventHandler onClick, bool isLast)
        {
            var button = new Button();
            button.AutoSize = false;
            button.Dock = DockStyle.Fill;
            button.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Margin = isLast ? new Padding(0, 0, 0, 0) : new Padding(0, 0, 10, 0);
            button.UseVisualStyleBackColor = true;
            button.Click += onClick;
            return button;
        }

        private void RefreshStatus()
        {
            DoubaoBrowserStatus status = _manager.GetStatus();
            _statusValueLabel.Text = status.DisplayText;
            _statusValueLabel.ForeColor = status.IsRunning ? Color.FromArgb(0, 128, 96) : Color.FromArgb(150, 64, 48);
            _processCountValueLabel.Text = Convert.ToString(status.ProcessCount);
            _processCountValueLabel.ForeColor = Color.FromArgb(35, 40, 48);

            string trayStatus = AppText.StatusPrefix + status.DisplayText + "，" + AppText.ProcessCountPrefix + status.ProcessCount;
            _trayStatusItem.Text = trayStatus;
            _notifyIcon.Text = LimitNotifyText(AppText.AppName + " - " + trayStatus);
        }

        private static string LimitNotifyText(string value)
        {
            if (value == null)
            {
                return AppText.AppName;
            }

            if (value.Length <= 63)
            {
                return value;
            }

            return value.Substring(0, 63);
        }

        private void StartBrowser()
        {
            OperationResult result = _manager.StartBrowser();
            RefreshStatus();
            ShowOperationResult(result);
        }

        private void CrashBrowser()
        {
            DialogResult confirm = MessageBox.Show(
                AppText.WarningText + Environment.NewLine + Environment.NewLine + "确认要继续吗？",
                AppText.CrashBrowser,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            OperationResult result = _manager.CrashBrowser();
            RefreshStatus();
            ShowOperationResult(result);
        }

        private void ShowOperationResult(OperationResult result)
        {
            _messageLabel.Text = result.Message;
            if (!result.Success)
            {
                MessageBox.Show(result.Message, AppText.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAbout()
        {
            using (var aboutForm = new AboutForm(GetPackageDate()))
            {
                aboutForm.ShowDialog(this);
            }
        }

        private void ShowMainWindow()
        {
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }

            Show();
            Activate();
            RefreshStatus();
        }

        private void HideToTray()
        {
            Hide();
            RefreshStatus();
        }

        private static DateTime GetPackageDate()
        {
            try
            {
                return File.GetLastWriteTime(Application.ExecutablePath);
            }
            catch
            {
                return DateTime.Now;
            }
        }

        private void ExitApplication()
        {
            _exitRequested = true;
            _notifyIcon.Visible = false;
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_exitRequested && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }

            _statusTimer.Stop();
            _statusTimer.Dispose();
            if (_registeredShowSignal != null)
            {
                _registeredShowSignal.Unregister(null);
            }
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _appIcon.Dispose();
            _warningImage.Dispose();
            _trayMenu.Dispose();
        }
    }
}
