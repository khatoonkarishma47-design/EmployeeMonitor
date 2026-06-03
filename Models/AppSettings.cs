using System;

namespace EmployeeMonitor.Models
{
    public class AppSettings
    {
        public EmailSettings Email { get; set; } = new();
        public MonitorSettings Monitor { get; set; } = new();
        public string EmployeeName { get; set; } = Environment.MachineName;
    }

    public class EmailSettings
    {
        public string SmtpHost { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public string SenderEmail { get; set; } = "";
        public string SenderPassword { get; set; } = "";
        public string RecipientEmail { get; set; } = "";
        public bool UseSsl { get; set; } = true;
    }

    public class MonitorSettings
    {
        public int ScreenshotIntervalMinutes { get; set; } = 5;
        public int InactivityThresholdSeconds { get; set; } = 120;
        public bool SendScreenshots { get; set; } = true;
        public bool SendDailyReport { get; set; } = true;
        public int DailyReportHour { get; set; } = 18;
    }
}
