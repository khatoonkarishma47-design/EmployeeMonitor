using System;
using System.IO;
using System.Windows.Forms;

namespace EmployeeMonitor
{
    static class Program
    {
        private static readonly string LogPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EmployeeMonitor", "error.log");

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                LogError("UnhandledException", ex);
                MessageBox.Show($"Unexpected error:\n{ex?.Message}\n\nSee log: {LogPath}", "Employee Monitor",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.ThreadException += (sender, e) =>
            {
                LogError("ThreadException", e.Exception);
                MessageBox.Show($"Error:\n{e.Exception.Message}\n\nSee log: {LogPath}", "Employee Monitor",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                using var app = new TrayApp();
                Application.Run(app);
            }
            catch (Exception ex)
            {
                LogError("Startup", ex);
                MessageBox.Show($"Startup error:\n{ex.Message}\n\n{ex.StackTrace}\n\nSee log: {LogPath}", "Employee Monitor",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void LogError(string source, Exception? ex)
        {
            try
            {
                var dir = Path.GetDirectoryName(LogPath);
                if (dir != null) Directory.CreateDirectory(dir);
                File.AppendAllText(LogPath,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {source}: {ex}\n\n");
            }
            catch { }
        }
    }
}
