using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace ColposcopeManager.Camera.Utils
{
    public struct Dpi
    {
        public Dpi(double x, double y)
        {
            DpiX = x;
            DpiY = y;

            Px2WpfX = 96 / DpiX;
            Px2WpfY = 96 / DpiY;
        }

        public double DpiX { get; }

        public double DpiY { get; }

        public double Px2WpfX { get; }

        public double Px2WpfY { get; }

        /// <summary>
        /// 英寸-厘米
        /// </summary>
        public static readonly double In2Cm = 2.54;
        /// <summary>
        /// 英寸-磅
        /// </summary>
        public static readonly double In2Pt = 72;
        /// <summary>
        /// 厘米-wpf
        /// </summary>
        public static readonly double Cm2Wpf = 96 / 2.54;
    }

    public sealed class DpiHelper
    {
        #region Graphics

        public static Dpi GetDpiByGraphics(IntPtr hWnd)
        {
            using (var graphics = Graphics.FromHwnd(hWnd))
            {
                return new Dpi(graphics.DpiX, graphics.DpiY);
            }
        }

        #endregion

        #region CompositionTarget

        public static Dpi GetDpiFromVisual(Visual visual)
        {
            var source = PresentationSource.FromVisual(visual);
            return source == null || source.CompositionTarget == null ? GetDpiByWin32(IntPtr.Zero) : new Dpi(96.0 * source.CompositionTarget.TransformToDevice.M11, 96.0 * source.CompositionTarget.TransformToDevice.M22);
        }

        #endregion

        #region Win32 API

        private const int LOGPIXELSX = 88;
        private const int LOGPIXELSY = 90;

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr hdc, int index);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDc);

        public static Dpi GetDpiByWin32(IntPtr hwnd)
        {
            var hDc = GetDC(hwnd);

            var dpiX = GetDeviceCaps(hDc, LOGPIXELSX);
            var dpiY = GetDeviceCaps(hDc, LOGPIXELSY);

            ReleaseDC(hwnd, hDc);
            return new Dpi(dpiX, dpiY);
        }

        #endregion
    }
}
