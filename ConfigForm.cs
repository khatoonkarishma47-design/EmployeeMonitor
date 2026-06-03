using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeMonitor.Models;
using EmployeeMonitor.Services;

namespace EmployeeMonitor
{
    public class ConfigForm : Form
    {
        private readonly ConfigService _configService;
        private TextBox _txtEmployeeName = null!;
        private TextBox _txtSmtpHost = null!;
        private NumericUpDown _numSmtpPort = null!;
        private TextBox _txtSenderEmail = null!;
        private TextBox _txtSenderPassword = null!;
        private TextBox _txtRecipientEmail = null!;
        private NumericUpDown _numScreenshotInterval = null!;
        private NumericUpDown _numInactivityThreshold = null!;
        private CheckBox _chkSendScreenshots = null!;
        private CheckBox _chkSendDailyReport = null!;
        private NumericUpDown _numDailyReportHour = null!;
        private Button _btnSave = null!;
        private Button _btnTestEmail = null!;

        public ConfigForm(ConfigService configService)
        {
            _configService = configService;
            InitializeComponents();
            LoadSettings();
        }

        private void InitializeComponents()
        {
            this.Text = "Employee Monitor - Configuration";
            this.Size = new Size(520, 620);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 250);

            var title = new Label
            {
                Text = "⚙ Employee Monitor Configuration",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 80),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            this.Controls.Add(title);

            int y = 55;
            int labelX = 20;
            int inputX = 180;
            int inputWidth = 300;

            // Employee Name
            AddLabel("Employee Name:", labelX, y);
            _txtEmployeeName = AddTextBox(inputX, y, inputWidth);
            y += 35;

            // Email Settings Group
            var emailGroup = new GroupBox
            {
                Text = "📧 Email Settings",
                Location = new Point(10, y),
                Size = new Size(490, 210),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            this.Controls.Add(emailGroup);

            int ey = 25;
            AddLabelToGroup("SMTP Host:", labelX, ey, emailGroup);
            _txtSmtpHost = AddTextBoxToGroup(inputX, ey, inputWidth - 30, emailGroup);
            _txtSmtpHost.Text = "smtp.gmail.com";
            ey += 35;

            AddLabelToGroup("SMTP Port:", labelX, ey, emailGroup);
            _numSmtpPort = new NumericUpDown
            {
                Location = new Point(inputX, ey),
                Width = 80,
                Minimum = 1,
                Maximum = 65535,
                Value = 587,
                Parent = emailGroup
            };
            emailGroup.Controls.Add(_numSmtpPort);
            ey += 35;

            AddLabelToGroup("Sender Email:", labelX, ey, emailGroup);
            _txtSenderEmail = AddTextBoxToGroup(inputX, ey, inputWidth - 30, emailGroup);
            ey += 35;

            AddLabelToGroup("App Password:", labelX, ey, emailGroup);
            _txtSenderPassword = AddTextBoxToGroup(inputX, ey, inputWidth - 30, emailGroup);
            _txtSenderPassword.UseSystemPasswordChar = true;
            ey += 35;

            AddLabelToGroup("Recipient Email:", labelX, ey, emailGroup);
            _txtRecipientEmail = AddTextBoxToGroup(inputX, ey, inputWidth - 30, emailGroup);

            y += 220;

            // Monitor Settings Group
            var monitorGroup = new GroupBox
            {
                Text = "🖥 Monitor Settings",
                Location = new Point(10, y),
                Size = new Size(490, 185),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            this.Controls.Add(monitorGroup);

            int my = 25;
            AddLabelToGroup("Screenshot Interval (min):", labelX, my, monitorGroup);
            _numScreenshotInterval = new NumericUpDown
            {
                Location = new Point(inputX, my),
                Width = 80,
                Minimum = 1,
                Maximum = 60,
                Value = 5,
                Parent = monitorGroup
            };
            monitorGroup.Controls.Add(_numScreenshotInterval);
            my += 35;

            AddLabelToGroup("Inactivity Threshold (sec):", labelX, my, monitorGroup);
            _numInactivityThreshold = new NumericUpDown
            {
                Location = new Point(inputX, my),
                Width = 80,
                Minimum = 10,
                Maximum = 600,
                Value = 120,
                Parent = monitorGroup
            };
            monitorGroup.Controls.Add(_numInactivityThreshold);
            my += 35;

            _chkSendScreenshots = new CheckBox
            {
                Text = "Send Screenshots via Email",
                Location = new Point(labelX, my),
                Checked = true,
                Parent = monitorGroup
            };
            monitorGroup.Controls.Add(_chkSendScreenshots);
            my += 25;

            _chkSendDailyReport = new CheckBox
            {
                Text = "Send Daily Activity Report",
                Location = new Point(labelX, my),
                Checked = true,
                Parent = monitorGroup
            };
            monitorGroup.Controls.Add(_chkSendDailyReport);
            my += 30;

            AddLabelToGroup("Daily Report Hour (0-23):", labelX, my, monitorGroup);
            _numDailyReportHour = new NumericUpDown
            {
                Location = new Point(inputX, my),
                Width = 80,
                Minimum = 0,
                Maximum = 23,
                Value = 18,
                Parent = monitorGroup
            };
            monitorGroup.Controls.Add(_numDailyReportHour);

            y += 195;

            // Buttons
            _btnTestEmail = new Button
            {
                Text = "📧 Test Email",
                Location = new Point(20, y),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            _btnTestEmail.Click += OnTestEmail;
            this.Controls.Add(_btnTestEmail);

            _btnSave = new Button
            {
                Text = "💾 Save Configuration",
                Location = new Point(160, y),
                Size = new Size(160, 35),
                BackColor = Color.FromArgb(60, 160, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            _btnSave.Click += OnSave;
            this.Controls.Add(_btnSave);

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(340, y),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnCancel.Click += (_, _) => this.Close();
            this.Controls.Add(btnCancel);

            // Info label
            var infoLabel = new Label
            {
                Text = "Note: For Gmail, use an App Password (not your regular password).\nGenerate one at: Google Account → Security → App Passwords",
                Location = new Point(20, y + 45),
                Size = new Size(470, 40),
                ForeColor = Color.FromArgb(120, 120, 120),
                Font = new Font("Segoe UI", 8)
            };
            this.Controls.Add(infoLabel);
        }

        private void LoadSettings()
        {
            var s = _configService.Settings;
            _txtEmployeeName.Text = s.EmployeeName;
            _txtSmtpHost.Text = s.Email.SmtpHost;
            _numSmtpPort.Value = s.Email.SmtpPort;
            _txtSenderEmail.Text = s.Email.SenderEmail;
            _txtSenderPassword.Text = s.Email.SenderPassword;
            _txtRecipientEmail.Text = s.Email.RecipientEmail;
            _numScreenshotInterval.Value = s.Monitor.ScreenshotIntervalMinutes;
            _numInactivityThreshold.Value = s.Monitor.InactivityThresholdSeconds;
            _chkSendScreenshots.Checked = s.Monitor.SendScreenshots;
            _chkSendDailyReport.Checked = s.Monitor.SendDailyReport;
            _numDailyReportHour.Value = s.Monitor.DailyReportHour;
        }

        private void OnSave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtSenderEmail.Text) ||
                string.IsNullOrWhiteSpace(_txtRecipientEmail.Text))
            {
                MessageBox.Show("Sender and Recipient email are required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var s = _configService.Settings;
            s.EmployeeName = _txtEmployeeName.Text;
            s.Email.SmtpHost = _txtSmtpHost.Text;
            s.Email.SmtpPort = (int)_numSmtpPort.Value;
            s.Email.SenderEmail = _txtSenderEmail.Text;
            s.Email.SenderPassword = _txtSenderPassword.Text;
            s.Email.RecipientEmail = _txtRecipientEmail.Text;
            s.Monitor.ScreenshotIntervalMinutes = (int)_numScreenshotInterval.Value;
            s.Monitor.InactivityThresholdSeconds = (int)_numInactivityThreshold.Value;
            s.Monitor.SendScreenshots = _chkSendScreenshots.Checked;
            s.Monitor.SendDailyReport = _chkSendDailyReport.Checked;
            s.Monitor.DailyReportHour = (int)_numDailyReportHour.Value;

            _configService.Save();
            MessageBox.Show("Configuration saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private async void OnTestEmail(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtSenderEmail.Text) ||
                string.IsNullOrWhiteSpace(_txtSenderPassword.Text) ||
                string.IsNullOrWhiteSpace(_txtRecipientEmail.Text))
            {
                MessageBox.Show("Please fill in all email fields first.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnTestEmail.Enabled = false;
            _btnTestEmail.Text = "Sending...";

            try
            {
                var testSettings = new EmailSettings
                {
                    SmtpHost = _txtSmtpHost.Text,
                    SmtpPort = (int)_numSmtpPort.Value,
                    SenderEmail = _txtSenderEmail.Text,
                    SenderPassword = _txtSenderPassword.Text,
                    RecipientEmail = _txtRecipientEmail.Text,
                    UseSsl = true
                };

                var emailService = new EmailService(testSettings);
                await emailService.SendScreenshotAsync(
                    _txtEmployeeName.Text,
                    _screenshotService.CaptureScreen(),
                    DateTime.Now);

                MessageBox.Show("Test email sent successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to send test email:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnTestEmail.Enabled = true;
                _btnTestEmail.Text = "📧 Test Email";
            }
        }

        private ScreenshotService _screenshotService = new();

        private void AddLabel(string text, int x, int y)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y + 5),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(label);
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(tb);
            return tb;
        }

        private void AddLabelToGroup(string text, int x, int y, GroupBox group)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y + 5),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                Parent = group
            };
            group.Controls.Add(label);
        }

        private TextBox AddTextBoxToGroup(int x, int y, int width, GroupBox group)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                Font = new Font("Segoe UI", 9),
                Parent = group
            };
            group.Controls.Add(tb);
            return tb;
        }
    }
}
