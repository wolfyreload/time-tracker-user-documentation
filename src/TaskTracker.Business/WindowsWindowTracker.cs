using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using TaskTracker.Business.Model;

namespace TaskTracker.Business;

public static class WindowsWindowTracker
{
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern int GetWindowTextLength(IntPtr hWnd);
        
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
        
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        
        [DllImport("kernel32.dll")]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr handle);

        [DllImport("psapi.dll")]
        private static extern uint GetModuleFileNameEx(IntPtr hWnd, IntPtr hModule, StringBuilder lpFileName, int nSize);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowRect(IntPtr hWnd, ref Rect rect);

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public readonly int Left;
            public readonly int Top;
            public readonly int Right;
            public readonly int Bottom;
        }
        
        private static string getTopWindowTitle()
        {
            var hWnd = GetForegroundWindow();
            var length = GetWindowTextLength(hWnd);
            var text = new StringBuilder(length + 1);
            GetWindowText(hWnd, text, text.Capacity);
            return text.ToString();
        }

        private static string getTopWindowApplicationPath()
        {
            var hWnd = GetForegroundWindow();
            uint lpdwProcessId;
            GetWindowThreadProcessId(hWnd, out lpdwProcessId);

            var hProcess = OpenProcess(0x0410, false, lpdwProcessId);

            var text = new StringBuilder(1000);

            GetModuleFileNameEx(hProcess, IntPtr.Zero, text, text.Capacity);

            CloseHandle(hProcess); 

            return text.ToString();
        }
        
        [SuppressMessage("Interoperability", "CA1416:Validate platform compatibility")]
        private static byte[]? getScreenshot()
        {
            var rect = new Rect();
            var foregroundWindowsHandle = GetForegroundWindow();
            GetWindowRect(foregroundWindowsHandle, ref rect);
            var bounds = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);

            if (bounds.Width == 0 || bounds.Height == 0) return null;

            var screenshot = new Bitmap(bounds.Width, bounds.Height);

            using var g = Graphics.FromImage(screenshot);
            g.CopyFromScreen(new Point(bounds.Left, bounds.Top), Point.Empty, bounds.Size);
            using var memoryStream = new MemoryStream();
            screenshot.Save(memoryStream, ImageFormat.Jpeg);
            var resultsAsBytes = memoryStream.ToArray();            
            
            return resultsAsBytes;
        }
        
        public static WindowInformationModel GetWindowInformation()
        {
            var model = new WindowInformationModel()
            {
                WindowTitle = getTopWindowTitle(),
                ApplicationPath = getTopWindowApplicationPath(),
                Screenshot = getScreenshot()
            };
            return model;
        }
}