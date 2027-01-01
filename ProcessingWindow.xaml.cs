using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Forms;

namespace AiAssistant
{
    public partial class ProcessingWindow : Window
    {
        private const int WINDOW_MARGIN = 1;

        public ProcessingWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => PositionWindowBottomRight();
        }

        public void UpdateStatus(string status)
        {
            StatusTextBlock.Text = status;
        }

        private void PositionWindowBottomRight()
        {
            var bottomRight = GetBottomRight();

            Left = bottomRight.X - Width - WINDOW_MARGIN;
            Top = bottomRight.Y;
            Opacity = 0;

            var finalTop = bottomRight.Y - Height - WINDOW_MARGIN;
            AnimatePopUp(finalTop);
        }

        private Point GetBottomRight()
        {
            var currentScreen = Screen.FromPoint(System.Windows.Forms.Cursor.Position);
            var workingArea = currentScreen.WorkingArea;
            var monitorBounds = currentScreen.Bounds;
            var monitorCenter = new NativePoint(
                monitorBounds.Left + monitorBounds.Width / 2,
                monitorBounds.Top + monitorBounds.Height / 2);
            var monitor = MonitorFromPoint(monitorCenter, MonitorDefaultToNearest);

            if (monitor == IntPtr.Zero)
            {
                throw new InvalidOperationException("Unable to determine the monitor for the cursor screen.");
            }

            var (dpiX, dpiY) = GetMonitorDpi(monitor);

            if (dpiX == 0 || dpiY == 0)
            {
                throw new InvalidOperationException("The selected monitor returned an invalid DPI value.");
            }

            return new Point(
                workingArea.Right * 96.0 / dpiX,
                workingArea.Bottom * 96.0 / dpiY);
        }

        private const uint MonitorDefaultToNearest = 2;
        private const int LogPixelsX = 88;
        private const int LogPixelsY = 90;

        private static (uint X, uint Y) GetMonitorDpi(IntPtr monitor)
        {
            try
            {
                var result = GetDpiForMonitor(monitor, MonitorDpiType.Effective, out var dpiX, out var dpiY);
                Marshal.ThrowExceptionForHR(result);
                return (dpiX, dpiY);
            }
            catch (DllNotFoundException)
            {
                return GetSystemDpi();
            }
            catch (EntryPointNotFoundException)
            {
                return GetSystemDpi();
            }
        }

        private static (uint X, uint Y) GetSystemDpi()
        {
            var deviceContext = GetDC(IntPtr.Zero);

            if (deviceContext == IntPtr.Zero)
            {
                throw new InvalidOperationException("Unable to retrieve the system display DPI.");
            }

            try
            {
                return ((uint)GetDeviceCaps(deviceContext, LogPixelsX), (uint)GetDeviceCaps(deviceContext, LogPixelsY));
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, deviceContext);
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr MonitorFromPoint(NativePoint point, uint flags);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr window);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr window, IntPtr deviceContext);

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr deviceContext, int index);

        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(IntPtr monitor, MonitorDpiType dpiType, out uint dpiX, out uint dpiY);

        private enum MonitorDpiType
        {
            Effective = 0,
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public NativePoint(int x, int y)
            {
                X = x;
                Y = y;
            }

            public int X;
            public int Y;
        }

        private void AnimatePopUp(double finalTop)
        {
            var slideAnimation = new DoubleAnimation
            {
                From = Top,
                To = finalTop,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.3 },
            };

            var fadeAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300),
            };

            BeginAnimation(TopProperty, slideAnimation);
            BeginAnimation(OpacityProperty, fadeAnimation);
        }
    }
}
