using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace ColposcopeManager.Core.CustomerControl
{
    [TemplatePart(Name = "PART_Canvas", Type = typeof(Canvas))]
    [TemplatePart(Name = "PART_Thumb", Type = typeof(Thumb))]
    public class ColorControl : Control
    {
        private Canvas _canvas;
        private Thumb _thumb;
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _canvas = GetTemplateChild("PART_Canvas") as Canvas;
            _thumb = GetTemplateChild("PART_Thumb") as Thumb;

            _canvas.MouseLeftButtonDown += _canvas_MouseLeftButtonDown;

            _thumb.DragDelta += _thumb_DragDelta;
            Init();
        }

        private void _thumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            var thumb = (Thumb)sender;
            double newLeft = Canvas.GetLeft(thumb) + e.HorizontalChange;
            double newTop = Canvas.GetTop(thumb) + e.VerticalChange;
            double canvasRight = _canvas.ActualWidth - thumb.ActualWidth;
            double canvasBottom = _canvas.ActualHeight - thumb.ActualHeight;
            if (newLeft < 0)
                newLeft = 0;
            else if (newLeft > canvasRight)
                newLeft = canvasRight;
            if (newTop < 0)
                newTop = 0;
            else if (newTop > canvasBottom)
                newTop = canvasBottom;
            Canvas.SetLeft(thumb, newLeft);
            Canvas.SetTop(thumb, newTop);
            GetAreaColor();
        }




        //public WriteableBitmap Bitmap 
        //{
        //    get { return (WriteableBitmap)GetValue(BitmapProperty); }
        //    set { SetValue(BitmapProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty BitmapProperty =
        //    DependencyProperty.Register("Bitmap", typeof(WriteableBitmap), typeof(ColorControl), new PropertyMetadata(null));




        public WriteableBitmap Bitmap
        {
            get { return (WriteableBitmap)GetValue(BitmapProperty); }
            set { SetValue(BitmapProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Bitmap.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty BitmapProperty =
            DependencyProperty.Register("Bitmap", typeof(WriteableBitmap), typeof(ColorControl), new PropertyMetadata(null));






        public SolidColorBrush SelectedBrush
        {
            get { return (SolidColorBrush)GetValue(SelectedBrushProperty); }
            set { SetValue(SelectedBrushProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedBrush.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedBrushProperty =
            DependencyProperty.Register("SelectedBrush", typeof(SolidColorBrush), typeof(ColorControl), new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));//new PropertyMetadata(Brushes.Black, new PropertyChangedCallback(OnSelectedBrushChanged)) PropertyMetadata(Brushes.Black));






        private void Init()
        {
            Bitmap = new WriteableBitmap((int)Width, (int)Height, 96, 96, PixelFormats.Bgra32, null);
            Bitmap.Lock();
            IntPtr backBuffer = Bitmap.BackBuffer;
            int stride = Bitmap.BackBufferStride;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    byte r, g, b;

                    double normalizedX = x / (Width - 1);
                    double normalizedY = y / (Height - 1);

                    HSVToRGB(normalizedX, normalizedY, 1, out r, out g, out b);

                    int pixelOffset = y * stride + x * 4;
                    Marshal.WriteByte(backBuffer, pixelOffset + 0, b);
                    Marshal.WriteByte(backBuffer, pixelOffset + 1, g);
                    Marshal.WriteByte(backBuffer, pixelOffset + 2, r);
                    Marshal.WriteByte(backBuffer, pixelOffset + 3, 0xFF);
                }
            }
            Bitmap.AddDirtyRect(new Int32Rect(0, 0, (int)Width, (int)Height));
            Bitmap.Unlock();
        }

        private void HSVToRGB(double h, double s, double v, out byte r, out byte g, out byte b)
        {
            if (s == 0)
            {
                r = g = b = (byte)(v * 255);
            }
            else
            {
                double hue = h * 6.0;
                int i = (int)Math.Floor(hue);
                double f = hue - i;
                double p = v * (1.0 - s);
                double q = v * (1.0 - s * f);
                double t = v * (1.0 - s * (1.0 - f));
                switch (i)
                {
                    case 0:
                        r = (byte)(v * 255);
                        g = (byte)(t * 255);
                        b = (byte)(p * 255);
                        break;
                    case 1:
                        r = (byte)(q * 255);
                        g = (byte)(v * 255);
                        b = (byte)(p * 255);
                        break;
                    case 2:
                        r = (byte)(p * 255);
                        g = (byte)(v * 255);
                        b = (byte)(t * 255);
                        break;
                    case 3:
                        r = (byte)(p * 255);
                        g = (byte)(q * 255);
                        b = (byte)(v * 255);
                        break;
                    case 4:
                        r = (byte)(t * 255);
                        g = (byte)(p * 255);
                        b = (byte)(v * 255);
                        break;
                    default:
                        r = (byte)(v * 255);
                        g = (byte)(p * 255);
                        b = (byte)(q * 255);
                        break;
                }
            }
        }
        private void _canvas_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var canvasPosition = e.GetPosition(_canvas);
            double newLeft = canvasPosition.X - _thumb.ActualWidth / 2;
            double newTop = canvasPosition.Y - _thumb.ActualHeight / 2;
            double canvasRight = _canvas.ActualWidth - _thumb.ActualWidth;
            double canvasBottom = _canvas.ActualHeight - _thumb.ActualHeight;
            if (newLeft < 0)
                newLeft = 0;
            else if (newLeft > canvasRight)
                newLeft = canvasRight;
            if (newTop < 0)
                newTop = 0;
            else if (newTop > canvasBottom)
                newTop = canvasBottom;
            Canvas.SetLeft(_thumb, newLeft);
            Canvas.SetTop(_thumb, newTop);
            var thumbPosition = e.GetPosition(_canvas);
            GetAreaColor(thumbPosition);



        }

        private void GetAreaColor(Point? _thumbPosition = null)
        {
            _thumbPosition = _thumbPosition == null ? _thumbPosition = _thumb.TranslatePoint(new Point(_thumb.ActualWidth / 2, _thumb.ActualHeight / 2), _canvas) : _thumbPosition;
            int xCoordinate = (int)_thumbPosition?.X;
            int yCoordinate = (int)_thumbPosition?.Y;
            if (xCoordinate >= 0 && xCoordinate < Bitmap.PixelWidth && yCoordinate >= 0 && yCoordinate < Bitmap.PixelHeight)
            {
                int stride = Bitmap.PixelWidth * (Bitmap.Format.BitsPerPixel / 8);
                byte[] pixels = new byte[Bitmap.PixelHeight * stride];
                Bitmap.CopyPixels(new Int32Rect(0, 0, Bitmap.PixelWidth, Bitmap.PixelHeight), pixels, stride, 0);
                int pixelIndex = yCoordinate * stride + xCoordinate * (Bitmap.Format.BitsPerPixel / 8);
                Color color = Color.FromArgb(pixels[pixelIndex + 3], pixels[pixelIndex + 2], pixels[pixelIndex + 1], pixels[pixelIndex]);

                SelectedBrush = new SolidColorBrush(color);
            }
        }
    }
}
