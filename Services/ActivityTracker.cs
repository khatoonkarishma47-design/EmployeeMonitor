using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EmployeeMonitor.Models;

namespace EmployeeMonitor.Services
{
    public class ActivityTracker
    {
        private readonly int _inactivityThresholdSeconds;
        private DateTime _lastActivityTime = DateTime.Now;
        private DateTime _lastCheckedTime = DateTime.Now;

        private readonly List<ActivitySegment> _segments = new();
        private ActivitySegment? _currentSegment;

        public TimeSpan TotalActiveTime { get; private set; } = TimeSpan.Zero;
        public TimeSpan TotalInactiveTime { get; private set; } = TimeSpan.Zero;

        [DllImport("user32.dll")]
        private static extern long GetLastInputInfo(ref LASTINPUTINFO plii);

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        public ActivityTracker(int inactivityThresholdSeconds)
        {
            _inactivityThresholdSeconds = inactivityThresholdSeconds;
        }

        public void Update()
        {
            var now = DateTime.Now;
            var idleSeconds = GetIdleSeconds();
            var isActive = idleSeconds < _inactivityThresholdSeconds;

            if (isActive && _currentSegment == null)
            {
                _currentSegment = new ActivitySegment { StartTime = now, IsActive = true };
            }
            else if (!isActive && _currentSegment == null)
            {
                _currentSegment = new ActivitySegment { StartTime = now, IsActive = false };
            }
            else if (_currentSegment != null && _currentSegment.IsActive != isActive)
            {
                _currentSegment.EndTime = now;
                _segments.Add(_currentSegment);

                if (_currentSegment.IsActive)
                    TotalActiveTime += _currentSegment.Duration;
                else
                    TotalInactiveTime += _currentSegment.Duration;

                _currentSegment = new ActivitySegment { StartTime = now, IsActive = isActive };
            }

            _lastActivityTime = now;
            _lastCheckedTime = now;
        }

        public (TimeSpan active, TimeSpan inactive) GetCurrentTotals()
        {
            var active = TotalActiveTime;
            var inactive = TotalInactiveTime;

            if (_currentSegment != null)
            {
                var currentDuration = DateTime.Now - _currentSegment.StartTime;
                if (_currentSegment.IsActive)
                    active += currentDuration;
                else
                    inactive += currentDuration;
            }

            return (active, inactive);
        }

        public string GenerateReport(string employeeName, DateTime date)
        {
            var (active, inactive) = GetCurrentTotals();
            var total = active + inactive;
            var activePercent = total.TotalSeconds > 0 ? (active.TotalSeconds / total.TotalSeconds) * 100 : 0;
            var inactivePercent = total.TotalSeconds > 0 ? (inactive.TotalSeconds / total.TotalSeconds) * 100 : 0;

            var report = new System.Text.StringBuilder();
            report.AppendLine($"═══════════════════════════════════════════");
            report.AppendLine($"  DAILY ACTIVITY REPORT");
            report.AppendLine($"═══════════════════════════════════════════");
            report.AppendLine($"  Employee: {employeeName}");
            report.AppendLine($"  Date:     {date:yyyy-MM-dd dddd}");
            report.AppendLine($"───────────────────────────────────────────");
            report.AppendLine($"  Active Time:     {active:hh\\:mm\\:ss} ({activePercent:F1}%)");
            report.AppendLine($"  Inactive Time:   {inactive:hh\\:mm\\:ss} ({inactivePercent:F1}%)");
            report.AppendLine($"  Total Tracked:   {total:hh\\:mm\\:ss}");
            report.AppendLine($"───────────────────────────────────────────");

            if (_segments.Count > 0)
            {
                report.AppendLine($"  ACTIVITY TIMELINE:");
                foreach (var seg in _segments)
                {
                    var icon = seg.IsActive ? "🟢" : "🔴";
                    var status = seg.IsActive ? "ACTIVE" : "INACTIVE";
                    report.AppendLine($"  {icon} {seg.StartTime:HH:mm:ss} - {seg.EndTime:HH:mm:ss}  {status}  ({seg.Duration:hh\\:mm\\:ss})");
                }

                if (_currentSegment != null)
                {
                    var icon = _currentSegment.IsActive ? "🟢" : "🔴";
                    var status = _currentSegment.IsActive ? "ACTIVE" : "INACTIVE";
                    var duration = DateTime.Now - _currentSegment.StartTime;
                    report.AppendLine($"  {icon} {_currentSegment.StartTime:HH:mm:ss} - NOW       {status}  ({duration:hh\\:mm\\:ss})");
                }
            }

            report.AppendLine($"═══════════════════════════════════════════");
            return report.ToString();
        }

        public List<ActivitySegment> GetSegments()
        {
            var all = new List<ActivitySegment>(_segments);
            if (_currentSegment != null)
            {
                all.Add(new ActivitySegment
                {
                    StartTime = _currentSegment.StartTime,
                    EndTime = DateTime.Now,
                    IsActive = _currentSegment.IsActive
                });
            }
            return all;
        }

        public void Reset()
        {
            _segments.Clear();
            _currentSegment = null;
            TotalActiveTime = TimeSpan.Zero;
            TotalInactiveTime = TimeSpan.Zero;
            _lastActivityTime = DateTime.Now;
            _lastCheckedTime = DateTime.Now;
        }

        private uint GetIdleSeconds()
        {
            var info = new LASTINPUTINFO();
            info.cbSize = (uint)Marshal.SizeOf(info);
            GetLastInputInfo(ref info);
            return ((uint)Environment.TickCount - info.dwTime) / 1000;
        }
    }

    public class ActivitySegment
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; }
        public TimeSpan Duration => EndTime - StartTime;
    }
}
