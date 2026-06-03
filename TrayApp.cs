using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeMonitor.Models;
using EmployeeMonitor.Services;

namespace EmployeeMonitor
{
    public class TrayApp : Form
    {
        private readonly NotifyIcon _trayIcon;
        private readonly ConfigService _configService;
        private readonly ScreenshotService _screenshotService;
        private readonly EmailService _emailService;
        private readonly ActivityTracker _activityTracker;

        private readonly Timer _screenshotTimer;
        private readonly Timer _activityTimer;
        private readonly Timer _reportTimer;
        private DateTime _lastReportDate;
        private bool _reportSentToday;

        public TrayApp()
        {
            _configService = new ConfigService();
            _screenshotService = new ScreenshotService();
            _emailService = new EmailService(_configService.Settings.Email);
            _activityTracker = new ActivityTracker(_configService.Settings.Monitor.InactivityThresholdSeconds);
            _lastReportDate = DateTime.Today;
            _reportSentToday = false;

            // Configure form to be invisible
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(-32000, -32000);
            this.Size = new Size(1, 1);
            this.Opacity = 0;

            // System tray icon
            _trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Information,
                Text = "Employee Monitor",
                Visible = true
            };

            BuildContextMenu();

            // Screenshot timer - every N minutes
            _screenshotTimer = new Timer
            {
                Interval = _configService.Settings.Monitor.ScreenshotIntervalMinutes * 60 * 1000
            };
            _screenshotTimer.Tick += async (_, _) => await OnScreenshotTick();

            // Activity tracking timer - every 10 seconds
            _activityTimer = new Timer
            {
                Interval = 10000
            };
            _activityTimer.Tick += OnActivityTick;

            // Report check timer - every 1 minute
            _reportTimer = new Timer
            {
                Interval = 60000
            };
            _reportTimer.Tick += async (_, _) => await OnReportTick();

            // Start timers
            _activityTimer.Start();
            _screenshotTimer.Start();
            _reportTimer.Start();

            // Take initial screenshot after 30 seconds
            var initTimer = new Timer { Interval = 30000 };
            initTimer.Tick += async (_, _) =>
            {
                await CaptureAndSendScreenshot();
                initTimer.Stop();
                initTimer.Dispose();
            };
            initTimer.Start();
        }

        private void BuildContextMenu()
        {
            var menu = new ContextMenuStrip();

            var statusItem = new ToolStripMenuItem($"Status: Running") { Enabled = false };
            var activeItem = new ToolStripMenuItem("Active: 00:00:00") { Name = "activeTime" };
            var inactiveItem = new ToolStripMenuItem("Inactive: 00:00:00") { Name = "inactiveTime" };
            var sep1 = new ToolStripSeparator();
            var configItem = new ToolStripMenuItem("⚙ Configuration", null, OnOpenConfig);
            var screenshotItem = new ToolStripMenuItem("📷 Take Screenshot Now", null, async (_, _) => await CaptureAndSendScreenshot());
            var reportItem = new ToolStripMenuItem("📊 Send Report Now", null, async (_, _) => await SendDailyReport());
            var sep2 = new ToolStripSeparator();
            var exitItem = new ToolStripMenuItem("Exit", null, OnExit);

            menu.Items.AddRange(new ToolStripItem[]
            {
                statusItem, activeItem, inactiveItem, sep1,
                configItem, screenshotItem, reportItem, sep2, exitItem
            });

            _trayIcon.ContextMenuStrip = menu;
        }

        private void OnActivityTick(object? sender, EventArgs e)
        {
            _activityTracker.Update();
            UpdateTrayStatus();
            CheckDayRollover();
        }

        private void UpdateTrayStatus()
        {
            var (active, inactive) = _activityTracker.GetCurrentTotals();
            _trayIcon.Text = $"Employee Monitor | Active: {active:hh\\:mm} | Inactive: {inactive:hh\\:mm}";

            if (_trayIcon.ContextMenuStrip != null)
            {
                foreach (ToolStripItem item in _trayIcon.ContextMenuStrip.Items)
                {
                    if (item.Name == "activeTime")
                        item.Text = $"Active: {active:hh\\:mm\\:ss}";
                    else if (item.Name == "inactiveTime")
                        item.Text = $"Inactive: {inactive:hh\\:mm\\:ss}";
                }
            }
        }

        private void CheckDayRollover()
        {
            if (DateTime.Today != _lastReportDate)
            {
                _lastReportDate = DateTime.Today;
                _reportSentToday = false;
                _activityTracker.Reset();
            }
        }

        private async Task OnScreenshotTick()
        {
            await CaptureAndSendScreenshot();
        }

        private async Task OnReportTick()
        {
            if (!_reportSentToday && DateTime.Now.Hour >= _configService.Settings.Monitor.DailyReportHour)
            {
                await SendDailyReport();
                _reportSentToday = true;
            }
        }

        private async Task CaptureAndSendScreenshot()
        {
            try
            {
                if (!_configService.IsConfigured()) return;

                var screenshot = _screenshotService.CaptureScreen();

                if (_configService.Settings.Monitor.SendScreenshots)
                {
                    await _emailService.SendScreenshotAsync(
                        _configService.Settings.EmployeeName,
                        screenshot,
                        DateTime.Now);
                }
            }
            catch (Exception ex)
            {
                _trayIcon.ShowBalloonTip(3000, "Employee Monitor", $"Screenshot error: {ex.Message}", ToolTipIcon.Warning);
            }
        }

        private async Task SendDailyReport()
        {
            try
            {
                if (!_configService.IsConfigured()) return;

                var report = _activityTracker.GenerateReport(_configService.Settings.EmployeeName, DateTime.Now);

                if (_configService.Settings.Monitor.SendDailyReport)
                {
                    await _emailService.SendDailyReportAsync(
                        _configService.Settings.EmployeeName,
                        report,
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        Array.Empty<byte>());
                }
            }
            catch (Exception ex)
            {
                _trayIcon.ShowBalloonTip(3000, "Employee Monitor", $"Report error: {ex.Message}", ToolTipIcon.Warning);
            }
        }

        private void OnOpenConfig(object? sender, EventArgs e)
        {
            var configForm = new ConfigForm(_configService);
            configForm.ShowDialog();

            // Refresh email service with new settings
            _emailService.UpdateSettings(_configService.Settings.Email);
            _screenshotTimer.Interval = _configService.Settings.Monitor.ScreenshotIntervalMinutes * 60 * 1000;
        }

        private void OnExit(object? sender, EventArgs e)
        {
            // Send final report before exiting
            try
            {
                if (_configService.IsConfigured())
                {
                    var report = _activityTracker.GenerateReport(_configService.Settings.EmployeeName, DateTime.Now);
                    _emailService.SendDailyReportAsync(
                        _configService.Settings.EmployeeName,
                        report,
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        Array.Empty<byte>()).Wait();
                }
            }
            catch { }

            _screenshotTimer.Stop();
            _activityTimer.Stop();
            _reportTimer.Stop();
            _trayIcon.Visible = false;
            Application.Exit();
        }

        protected override void SetVisibleCore(bool value)
        {
            base.SetVisibleCore(false);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
    }
}
