using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows;

namespace ColposcopeManager.Core.CustomerControl
{
    [ContentProperty("DrawingCanvas")]
    [TemplatePart(Name = "Part_ScrollViewer", Type = typeof(ScrollViewer))]
    public sealed class DrawingCanvasViewer : Control
    {
        #region 依赖属性

        public static readonly DependencyProperty DrawingCanvasProperty = DependencyProperty.Register("DrawingCanvas", typeof(DrawingCanvas), typeof(DrawingCanvasViewer));
        /// <summary>
        /// 画板
        /// </summary>
        public DrawingCanvas DrawingCanvas { get => (DrawingCanvas)GetValue(DrawingCanvasProperty); set => SetValue(DrawingCanvasProperty, value); }

        public static readonly DependencyProperty BackgroundImageProperty = DependencyProperty.Register("BackgroundImage", typeof(BitmapSource), typeof(DrawingCanvasViewer), new PropertyMetadata(OnBackgroundImagePropertyChanged));

        private static void OnBackgroundImagePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var viewer = (DrawingCanvasViewer)d;
            if (double.IsNaN(viewer.Zoom))
            {
                viewer.EnsureZoom();
            }
            viewer.EnsureInnerSize();
        }

        /// <summary>
        /// 背景图
        /// </summary>
        public BitmapSource BackgroundImage { get => (BitmapSource)GetValue(BackgroundImageProperty); set => SetValue(BackgroundImageProperty, value); }

        public static readonly DependencyProperty InnerWidthProperty = DependencyProperty.Register("InnerWidth", typeof(double), typeof(DrawingCanvasViewer), new PropertyMetadata(double.NaN));

        public double InnerWidth { get => (double)GetValue(InnerWidthProperty); set => SetValue(InnerWidthProperty, value); }

        public static readonly DependencyProperty InnerHeightProperty = DependencyProperty.Register("InnerHeight", typeof(double), typeof(DrawingCanvasViewer), new PropertyMetadata(double.NaN));

        public double InnerHeight { get => (double)GetValue(InnerHeightProperty); set => SetValue(InnerHeightProperty, value); }

        public static readonly DependencyProperty ImageWidthProperty = DependencyProperty.Register("ImageWidth", typeof(double), typeof(DrawingCanvasViewer), new PropertyMetadata(double.NaN));

        public double ImageWidth { get => (double)GetValue(ImageWidthProperty); set => SetValue(ImageWidthProperty, value); }

        public static readonly DependencyProperty ImageHeightProperty = DependencyProperty.Register("ImageHeight", typeof(double), typeof(DrawingCanvasViewer), new PropertyMetadata(double.NaN));

        public double ImageHeight { get => (double)GetValue(ImageHeightProperty); set => SetValue(ImageHeightProperty, value); }

        public static readonly DependencyProperty ZoomProperty = DependencyProperty.Register("Zoom", typeof(double), typeof(DrawingCanvasViewer), new PropertyMetadata(double.NaN, OnZoomPropertyChanged));

        private static void OnZoomPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var viewer = (DrawingCanvasViewer)d;
            viewer.EnsureInnerSize();
            viewer.EnsureImageSize();
        }

        /// <summary>
        /// 缩放百分比
        /// </summary>
        public double Zoom { get => (double)GetValue(ZoomProperty); set => SetValue(ZoomProperty, value); }

        public static readonly DependencyProperty IsZoomProperty = DependencyProperty.Register("IsZoom", typeof(bool), typeof(DrawingCanvasViewer), new PropertyMetadata(true));

        public bool IsZoom { get => (bool)GetValue(IsZoomProperty); set => SetValue(IsZoomProperty, value); }

        #endregion

        #region 构造器

        static DrawingCanvasViewer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DrawingCanvasViewer), new FrameworkPropertyMetadata(typeof(DrawingCanvasViewer)));
        }

        public DrawingCanvasViewer()
        {
            Loaded += OnFirstLoaded;
        }

        #endregion

        #region 公开方法

        public void ScrollBy(double dx, double dy)
        {
            if (!CanDrag)
                return;

            if (dx != 0)
                scrollViewer.ScrollToHorizontalOffset(scrollViewer.HorizontalOffset + dx);
            if (dy != 0)
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + dy);
        }

        #endregion

        #region 私有方法

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (scrollViewer != null)
                scrollViewer.ScrollChanged -= OnScrollChanged;

            scrollViewer = Template.FindName("Part_ScrollViewer", this) as ScrollViewer;

            if (scrollViewer == null)
                throw new NullReferenceException("模板找不到Part_ScrollViewer");
        }

        private void OnFirstLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnFirstLoaded;

            if (BackgroundImage == null || scrollViewer == null)
                return;

            if (double.IsNaN(Zoom))
                EnsureZoom();

            EnsureInnerSize();
            SizeChanged += OnSizeChanged;
            OnSizeChanged(sender, e);

            scrollViewer.ScrollChanged += OnScrollChanged;
        }

        private void EnsureZoom()
        {
            if (BackgroundImage == null || scrollViewer == null)
            {
                ClearValue(ZoomProperty);
                return;
            }

            var zoom = Math.Min(scrollViewer.ViewportWidth / BackgroundImage.Width, scrollViewer.ViewportHeight / BackgroundImage.Height);
            SetCurrentValue(ZoomProperty, Math.Min(1, zoom));
        }

        private void EnsureInnerSize()
        {
            if (BackgroundImage == null || scrollViewer == null || double.IsNaN(Zoom))
            {
                ClearValue(InnerWidthProperty);
                ClearValue(InnerHeightProperty);
                return;
            }

            var width = BackgroundImage.Width * Zoom;
            var height = BackgroundImage.Height * Zoom;

            if (width < scrollViewer.ViewportWidth)
                width = scrollViewer.ViewportWidth;

            if (height < scrollViewer.ViewportHeight)
                height = scrollViewer.ViewportHeight;

            scrollViewer.ScrollChanged -= OnScrollChanged;

            SetValue(InnerWidthProperty, width);
            SetValue(InnerHeightProperty, height);

            scrollViewer.ScrollChanged += OnScrollChanged;

            EnsureScrollOffset();
        }

        private void EnsureImageSize()
        {
            if (BackgroundImage == null || double.IsNaN(Zoom))
            {
                ClearValue(ImageWidthProperty);
                ClearValue(ImageHeightProperty);
                return;
            }

            SetValue(ImageWidthProperty, BackgroundImage.Width * Zoom);
            SetValue(ImageHeightProperty, BackgroundImage.Height * Zoom);
        }

        private void EnsureScrollOffset()
        {
            var offsetX = (InnerWidth - scrollViewer.ActualWidth) * center.X;
            var offsetY = (InnerHeight - scrollViewer.ActualHeight) * center.Y;

            scrollViewer.ScrollToHorizontalOffset(offsetX);
            scrollViewer.ScrollToVerticalOffset(offsetY);
        }

        private void OnSizeChanged(object sender, RoutedEventArgs e)
        {
            EnsureScrollOffset();
            //if (scrollViewer.RenderSize != scrollViewer.DesiredSize)
            //{
            //    var zoom = Math.Min(scrollViewer.RenderSize.Width / BackgroundImage.Width, scrollViewer.RenderSize.Height / BackgroundImage.Height);
            //    SetCurrentValue(ZoomProperty, Math.Min(1, zoom));
            //}

        }

        private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (InnerWidth == scrollViewer.ActualWidth)
            {
                center.X = 0.5;
                center.Y = 0.5;
            }
            else
            {
                center.X = InnerWidth == scrollViewer.ActualWidth ? 0 : scrollViewer.HorizontalOffset / (InnerWidth - scrollViewer.ActualWidth);
                center.Y = InnerHeight == scrollViewer.ActualHeight ? 0 : scrollViewer.VerticalOffset / (InnerHeight - scrollViewer.ActualHeight);
            }
        }

        protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
        {
            if (IsZoom)
                Zoom *= 1 + (e.Delta > 0 ? scale : -scale);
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

        public bool CanDrag => scrollViewer != null && (InnerHeight > scrollViewer.ViewportHeight || InnerWidth > scrollViewer.ViewportWidth);

        #endregion

        #region 字段

        private ScrollViewer scrollViewer;
        private Point center = new Point(0.5, 0.5);
        private double scale = 0.05;

        #endregion
    }
}
