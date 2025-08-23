using System;
using System.Drawing;
using System.Windows.Forms;

namespace dataflow_cs.Presentation.Views.Windows
{
    /// <summary>
    /// 自定义错误显示窗体
    /// </summary>
    public partial class ErrorForm : Form
    {
        private bool _detailsExpanded = false;
        private const int CollapsedHeight = 200;
        private const int ExpandedHeight = 500;

        public ErrorForm(string message, string details)
        {
            InitializeComponent();
            
            // 设置窗体属性
            this.Text = "错误";
            this.Icon = SystemIcons.Error;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(600, CollapsedHeight);

            // 创建控件
            CreateControls(message, details);
        }

        private void CreateControls(string message, string details)
        {
            // 错误图标
            PictureBox iconPictureBox = new PictureBox
            {
                Image = SystemIcons.Error.ToBitmap(),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(32, 32),
                Location = new Point(20, 20)
            };

            // 错误消息标签
            Label messageLabel = new Label
            {
                Text = message,
                AutoSize = false,
                Size = new Size(500, 40),
                Location = new Point(60, 20),
                Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Bold)
            };

            // 详细信息按钮
            Button detailsButton = new Button
            {
                Text = "显示详细信息 >>",
                Size = new Size(120, 25),
                Location = new Point(20, 70),
                FlatStyle = FlatStyle.System
            };
            detailsButton.Click += (s, e) => ToggleDetails();

            // 详细信息文本框
            TextBox detailsTextBox = new TextBox
            {
                Text = details,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                Size = new Size(550, 250),
                Location = new Point(20, 100),
                Visible = false
            };

            // 确定按钮
            Button okButton = new Button
            {
                Text = "确定",
                Size = new Size(80, 25),
                Location = new Point(490, 70),
                DialogResult = DialogResult.OK
            };

            // 复制按钮
            Button copyButton = new Button
            {
                Text = "复制错误信息",
                Size = new Size(120, 25),
                Location = new Point(150, 70)
            };
            copyButton.Click += (s, e) =>
            {
                try
                {
                    Clipboard.SetText($"错误: {message}\n\n详细信息:\n{details}");
                    MessageBox.Show("错误信息已复制到剪贴板", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"复制失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // 添加控件到窗体
            this.Controls.Add(iconPictureBox);
            this.Controls.Add(messageLabel);
            this.Controls.Add(detailsButton);
            this.Controls.Add(detailsTextBox);
            this.Controls.Add(okButton);
            this.Controls.Add(copyButton);

            // 保存引用以便后续使用
            this.Tag = new { DetailsButton = detailsButton, DetailsTextBox = detailsTextBox };
        }

        private void ToggleDetails()
        {
            var controls = (dynamic)this.Tag;
            _detailsExpanded = !_detailsExpanded;

            if (_detailsExpanded)
            {
                controls.DetailsButton.Text = "<< 隐藏详细信息";
                controls.DetailsTextBox.Visible = true;
                this.Height = ExpandedHeight;
            }
            else
            {
                controls.DetailsButton.Text = "显示详细信息 >>";
                controls.DetailsTextBox.Visible = false;
                this.Height = CollapsedHeight;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ErrorForm
            // 
            this.ClientSize = new System.Drawing.Size(584, 161);
            this.Name = "ErrorForm";
            this.ResumeLayout(false);
        }
    }
}