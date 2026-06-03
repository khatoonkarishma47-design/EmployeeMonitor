using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace EmployeeMonitor.Services
{
    public class ScreenshotService
    {
        public byte[] CaptureScreen()
        {
            var bounds = GetTotalScreenBounds();
            using var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
            using var graphics = Graphics.FromImage(bitmap);

            graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

            using var ms = new MemoryStream();
            bitmap.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }

        public string CaptureAndSave(string outputFolder)
        {
            Directory.CreateDirectory(outputFolder);

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var filename = $"screenshot_{timestamp}.jpg";
            var filepath = Path.Combine(outputFolder, filename);

            var imageBytes = CaptureScreen();
            File.WriteAllBytes(filepath, imageBytes);

            return filepath;
        }

        private Rectangle GetTotalScreenBounds()
        {
            var bounds = Rectangle.Empty;

            foreach (Screen screen in Screen.AllScreens)
            {
                if (bounds.IsEmpty)
                    bounds = screen.Bounds;
                else
                    bounds = Rectangle.Union(bounds, screen.Bounds);
            }

            if (bounds.IsEmpty)
            {
                var primary = Screen.PrimaryScreen;
                return primary != null ? primary.Bounds : new Rectangle(0, 0, 1920, 1080);
            }
            return bounds;
        }
    }
}
