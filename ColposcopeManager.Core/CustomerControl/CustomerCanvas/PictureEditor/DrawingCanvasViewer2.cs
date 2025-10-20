using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace ColposcopeManager.Core.CustomerControl
{
    [ContentProperty("DrawingCanvas")]
    public class DrawingCanvasViewer2 : Control
    {
        #region 依赖属性

        public static readonly DependencyProperty DrawingCanvasProperty = DependencyProperty.Register("DrawingCanvas", typeof(DrawingCanvas), typeof(DrawingCanvasViewer2));
        /// <summary>
        /// 画板
        /// </summary>
        public DrawingCanvas DrawingCanvas { get => (DrawingCanvas)GetValue(DrawingCanvasProperty); set => SetValue(DrawingCanvasProperty, value); }

        public static readonly DependencyProperty BackgroundImageProperty = DependencyProperty.Register("BackgroundImage", typeof(BitmapSource), typeof(DrawingCanvasViewer2), new PropertyMetadata(OnBackgroundImagePropertyChanged));

        private static void OnBackgroundImagePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var viewer = (DrawingCanvasViewer2)d;
            viewer.EnsureInnerSize();
        }
        public static readonly DependencyProperty ParentFUProperty = DependencyProperty.Register("ParentFU", typeof(FrameworkElement), typeof(DrawingCanvasViewer2));
        public FrameworkElement ParentFU { get => (FrameworkElement)GetValue(ParentFUProperty); set => SetValue(ParentFUProperty, value); }
        /// <summary>
        /// 背景图
        /// </summary>
        public BitmapSource BackgroundImage { get => (BitmapSource)GetValue(BackgroundImageProperty); set => SetValue(BackgroundImageProperty, value); }

        public static readonly DependencyProperty InnerWidthProperty = DependencyProperty.Register("InnerWidth", typeof(double), typeof(DrawingCanvasViewer2), new PropertyMetadata(double.NaN));

        public double InnerWidth { get => (double)GetValue(InnerWidthProperty); set => SetValue(InnerWidthProperty, value); }

        public static readonly DependencyProperty InnerHeightProperty = DependencyProperty.Register("InnerHeight", typeof(double), typeof(DrawingCanvasViewer2), new PropertyMetadata(double.NaN));

        public double InnerHeight { get => (double)GetValue(InnerHeightProperty); set => SetValue(InnerHeightProperty, value); }

        public static readonly DependencyProperty ImageWidthProperty = DependencyProperty.Register("ImageWidth", typeof(double), typeof(DrawingCanvasViewer2), new PropertyMetadata(double.NaN));

        public double ImageWidth { get => (double)GetValue(ImageWidthProperty); set => SetValue(ImageWidthProperty, value); }

        public static readonly DependencyProperty ImageHeightProperty = DependencyProperty.Register("ImageHeight", typeof(double), typeof(DrawingCanvasViewer2), new PropertyMetadata(double.NaN));

        public double ImageHeight { get => (double)GetValue(ImageHeightProperty); set => SetValue(ImageHeightProperty, value); }

        public static readonly DependencyProperty ZoomProperty = DependencyProperty.Register("Zoom", typeof(double), typeof(DrawingCanvasViewer2), new PropertyMetadata(double.NaN, OnZoomPropertyChanged));

        private static void OnZoomPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var viewer = (DrawingCanvasViewer2)d;
            viewer.EnsureInnerSize();
            viewer.EnsureImageSize();
        }

        /// <summary>
        /// 缩放百分比
        /// </summary>
        public double Zoom { get => (double)GetValue(ZoomProperty); set => SetValue(ZoomProperty, value); }

        public static readonly DependencyProperty IsZoomProperty = DependencyProperty.Register("IsZoom", typeof(bool), typeof(DrawingCanvasViewer2), new PropertyMetadata(true));

        public bool IsZoom { get => (bool)GetValue(IsZoomProperty); set => SetValue(IsZoomProperty, value); }

        #endregion

        #region 构造器

        static DrawingCanvasViewer2()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DrawingCanvasViewer2), new FrameworkPropertyMetadata(typeof(DrawingCanvasViewer2)));
        }

        public DrawingCanvasViewer2()
        {
            Loaded += OnFirstLoaded;
        }

        #endregion

        #region 公开方法


        #endregion

        #region 私有方法

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
        }

        private void OnFirstLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnFirstLoaded;

            if (BackgroundImage == null)
                return;

            _transformGroup = new TransformGroup();
            scaleTransform = new ScaleTransform(1.0, 1.0);
            translateTransform = new TranslateTransform(0, 0);
            _transformGroup.Children.Add(scaleTransform);
            _transformGroup.Children.Add(translateTransform);
            this.RenderTransform = _transformGroup;
            this.RenderTransformOrigin = new Point(0, 0);
            this.MouseLeftButtonDown += MasterImage_MouseLeftButtonDown;
            this.MouseLeftButtonUp += MasterImage_MouseLeftButtonUp;
            this.MouseMove += MasterImage_MouseMove;
            EnsureInnerSize();
        }

        #region 移动，缩放
        private bool m_IsMouseLeftButtonDown = false;
        private System.Windows.Point m_PreviousMousePoint;

        private void MasterImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Control c = sender as Control;
            if (c == null)
                return;
            c.CaptureMouse();
            m_IsMouseLeftButtonDown = true;
            m_PreviousMousePoint = ParentFU != null ? e.GetPosition(ParentFU) : e.GetPosition(this);
        }
        private void MasterImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Control c = sender as Control;
            if (c == null)
                return;
            c.ReleaseMouseCapture();
            m_IsMouseLeftButtonDown = false;

            //SetTransform();
        }
        private void DoImageMove(Control c, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
                return;
            System.Windows.Point position = ParentFU != null ? e.GetPosition(ParentFU) : e.GetPosition(this);
            translateTransform.X += position.X - m_PreviousMousePoint.X;
            translateTransform.Y += position.Y - m_PreviousMousePoint.Y;
            m_PreviousMousePoint = position;
            //SetTransform();
        }
        private void MasterImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (m_IsMouseLeftButtonDown)
            {
                Control c = sender as Control;
                if (c == null)
                    return;
                DoImageMove(c, e);
            }
        }
        private void DowheelZoom(System.Windows.Point point, double delta)
        {
            var pointToContent = _transformGroup.Inverse.Transform(point);
            if (scaleTransform.ScaleX + delta < 0.5) return;
            scaleTransform.ScaleX += delta;
            scaleTransform.ScaleY += delta;
            scaleTransform.CenterX = pointToContent.X;
            scaleTransform.CenterY = pointToContent.Y;
        }
        public void ZoomToPoint(Point screenPoint, double delta, bool adjustTranslation = true)
        {
            if (_transformGroup == null) return;
            try
            {
                // 将屏幕坐标转换为内容坐标
                var contentPoint = _transformGroup.Inverse.Transform(screenPoint);

                // 计算新缩放比例
                double currentScale = scaleTransform.ScaleX;
                double newScale = CalculateNewScale(currentScale, delta);

                if (Math.Abs(newScale - currentScale) < 0.001) return;

                if (adjustTranslation)
                {
                    ZoomWithTranslation(screenPoint, contentPoint, currentScale, newScale);
                }
                else
                {
                    ZoomWithoutTranslation(contentPoint, newScale);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Zoom error: {ex.Message}");
            }
        }

        private double CalculateNewScale(double currentScale, double delta)
        {
            double newScale = currentScale + delta;
            return Math.Max(0.2, Math.Min(10.0, newScale));
        }

        private void ZoomWithTranslation(Point screenPoint, Point contentPoint, double oldScale, double newScale)
        {
            // 保存当前平移值
            double currentTranslateX = translateTransform.X;
            double currentTranslateY = translateTransform.Y;

            // 临时重置平移以计算正确的缩放
            translateTransform.X = 0;
            translateTransform.Y = 0;

            // 设置缩放中心并应用缩放
            scaleTransform.CenterX = contentPoint.X;
            scaleTransform.CenterY = contentPoint.Y;
            scaleTransform.ScaleX = newScale;
            scaleTransform.ScaleY = newScale;

            // 计算缩放后的内容点在新坐标系中的屏幕位置
            var newScreenPoint = _transformGroup.Transform(contentPoint);

            // 恢复平移并调整以保持缩放点位置
            translateTransform.X = currentTranslateX + (screenPoint.X - newScreenPoint.X);
            translateTransform.Y = currentTranslateY + (screenPoint.Y - newScreenPoint.Y);
        }

        private void ZoomWithoutTranslation(Point contentPoint, double newScale)
        {
            scaleTransform.CenterX = contentPoint.X;
            scaleTransform.CenterY = contentPoint.Y;
            scaleTransform.ScaleX = newScale;
            scaleTransform.ScaleY = newScale;
        }
        #endregion

        private void EnsureInnerSize()
        {
            if (BackgroundImage == null || double.IsNaN(Zoom))
            {
                ClearValue(InnerWidthProperty);
                ClearValue(InnerHeightProperty);
                return;
            }

            var width = BackgroundImage.PixelWidth * Zoom;
            var height = BackgroundImage.PixelHeight * Zoom;

            SetValue(WidthProperty, width);
            SetValue(HeightProperty, height);
            SetValue(InnerWidthProperty, width);
            SetValue(InnerHeightProperty, height);
        }

        private void EnsureImageSize()
        {
            if (BackgroundImage == null || double.IsNaN(Zoom))
            {
                ClearValue(ImageWidthProperty);
                ClearValue(ImageHeightProperty);
                return;
            }
            SetValue(ImageWidthProperty, BackgroundImage.PixelWidth * Zoom);
            SetValue(ImageHeightProperty, BackgroundImage.PixelWidth * Zoom);
        }


        protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
        {
            var point = ParentFU != null ? e.GetPosition(ParentFU) : e.GetPosition(this);
            var delta = e.Delta * 0.0001;
            DowheelZoom(point, delta);
            //if (IsZoom)
            //    Zoom *= 1 + (e.Delta > 0 ? scale : -scale);
            e.Handled = true;
        }
        protected override Size ArrangeOverride(Size arrangeBounds)
        {
            return base.ArrangeOverride(arrangeBounds);
        }
        protected override Size MeasureOverride(Size constraint)
        {
            return base.MeasureOverride(constraint);
        }

        #endregion

        #region 属性

        public bool CanDrag => true;

        public TransformGroup _transformGroup;
        public TranslateTransform translateTransform;
        public ScaleTransform scaleTransform;
        #endregion

        #region 字段

        private Point center = new Point(0.5, 0.5);
        private double scale = 0.05;

        #endregion
    }
}
