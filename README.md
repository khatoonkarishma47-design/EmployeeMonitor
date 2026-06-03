# Employee Monitor

A Windows .NET application that captures screenshots at configurable intervals and sends them to a configured email address, while tracking active/inactive time throughout the day.

## Features

- **Screenshot Capture** — Takes screenshots every 5 minutes (configurable) and emails them as JPEG attachments
- **Activity Tracking** — Monitors keyboard/mouse idle time to determine active vs inactive periods
- **Daily Report** — Sends an email summary at a configurable hour with total active/inactive time and a timeline
- **System Tray** — Runs silently in the system tray with live status display
- **Configurable UI** — Right-click tray icon → Configuration to set email and monitoring settings
- **Test Email** — Built-in test email button to verify your SMTP settings

## Prerequisites

- Windows 10/11
- .NET 8.0 SDK or Runtime — [Download](https://dotnet.microsoft.com/download/dotnet/8.0)

## Quick Start

### 1. Build

```bash
cd EmployeeMonitor
dotnet build
```

### 2. Run

```bash
dotnet run
```

### 3. Configure

1. Right-click the system tray icon → **Configuration**
2. Fill in:
   - **Employee Name** — Display name in reports
   - **SMTP Host** — e.g., `smtp.gmail.com`
   - **SMTP Port** — e.g., `587`
   - **Sender Email** — Your Gmail address
   - **App Password** — Gmail App Password (NOT your regular password)
   - **Recipient Email** — Admin/manager email to receive reports
3. Click **Test Email** to verify
4. Click **Save Configuration**

### 4. Publish as Standalone EXE

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

Output: `bin\Release\net8.0-windows\win-x64\publish\EmployeeMonitor.exe`

This single `.exe` can be copied to any Windows machine — no .NET runtime needed.

## Gmail App Password Setup

1. Go to [Google Account](https://myaccount.google.com/) → **Security**
2. Enable **2-Step Verification** (if not already)
3. Go to **App Passwords** (search in security settings)
4. Generate a new app password for "Mail" on "Windows Computer"
5. Copy the 16-character password and paste it in the **App Password** field

## Configuration File

Settings are stored at: `%APPDATA%\EmployeeMonitor\appsettings.json`

Example:
```json
{
  "EmployeeName": "John Doe",
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderPassword": "xxxx xxxx xxxx xxxx",
    "RecipientEmail": "admin@company.com",
    "UseSsl": true
  },
  "Monitor": {
    "ScreenshotIntervalMinutes": 5,
    "InactivityThresholdSeconds": 120,
    "SendScreenshots": true,
    "SendDailyReport": true,
    "DailyReportHour": 18
  }
}
```

## How It Works

| Timer | Interval | Purpose |
|-------|----------|---------|
| Activity Timer | 10 sec | Checks system idle time via Win32 API, tracks active/inactive segments |
| Screenshot Timer | 5 min (configurable) | Captures all monitors, emails as JPEG |
| Report Timer | 1 min | Checks if daily report hour reached, sends summary email |

**Inactivity Detection**: Uses `GetLastInputInfo` Win32 API — if no keyboard/mouse input for 120 seconds (configurable), the user is considered inactive.

## Auto-Start on Windows Login

1. Press `Win + R`, type `shell:startup`, press Enter
2. Create a shortcut to `EmployeeMonitor.exe` in that folder

## Uninstall

1. Delete the application files
2. Delete `%APPDATA%\EmployeeMonitor\` folder
3. Remove startup shortcut if added
