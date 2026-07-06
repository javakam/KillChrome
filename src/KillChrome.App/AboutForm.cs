using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace KillChrome.App
{
    public sealed class AboutForm : Form
    {
        public AboutForm(DateTime packageDate)
        {
            Text = AppText.HelpTitle;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(380, 190);
            Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            Controls.Add(CreateLayout(packageDate));
        }

        private Control CreateLayout(DateTime packageDate)
        {
            var panel = new TableLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(20);
            panel.ColumnCount = 2;
            panel.RowCount = 5;
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            panel.Controls.Add(CreateKeyLabel("版本："), 0, 0);
            panel.Controls.Add(CreateValueLabel("v" + AppText.Version), 1, 0);
            panel.Controls.Add(CreateKeyLabel("打包日期："), 0, 1);
            panel.Controls.Add(CreateValueLabel(packageDate.ToString("yyyy-MM-dd HH:mm")), 1, 1);
            panel.Controls.Add(CreateKeyLabel("作者："), 0, 2);
            panel.Controls.Add(CreateValueLabel("javakam"), 1, 2);
            panel.Controls.Add(CreateKeyLabel("GitHub："), 0, 3);
            panel.Controls.Add(CreateGithubLink(), 1, 3);

            var closeButton = new Button();
            closeButton.Text = "确定";
            closeButton.Width = 86;
            closeButton.Height = 32;
            closeButton.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            closeButton.DialogResult = DialogResult.OK;
            panel.Controls.Add(closeButton, 1, 4);
            AcceptButton = closeButton;

            return panel;
        }

        private static Label CreateKeyLabel(string text)
        {
            var label = new Label();
            label.AutoSize = true;
            label.Text = text;
            label.Margin = new Padding(0, 0, 8, 12);
            return label;
        }

        private static Label CreateValueLabel(string text)
        {
            var label = new Label();
            label.AutoSize = true;
            label.Text = text;
            label.Margin = new Padding(0, 0, 0, 12);
            return label;
        }

        private static LinkLabel CreateGithubLink()
        {
            var link = new LinkLabel();
            link.AutoSize = true;
            link.Text = AppText.GithubUrl;
            link.Margin = new Padding(0, 0, 0, 12);
            link.LinkClicked += delegate
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = AppText.GithubUrl,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("打开 GitHub 地址失败：" + ex.Message, AppText.HelpTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            return link;
        }
    }
}
