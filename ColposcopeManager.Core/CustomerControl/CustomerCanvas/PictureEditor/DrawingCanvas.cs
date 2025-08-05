using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Xml.Serialization;

using ColposcopeManager.Core.CustomerControl.PictureEditor;
using ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools;
using ColposcopeManager.Core.Utils;

namespace ColposcopeManager.Core.CustomerControl
{
    [ContentProperty]
    public sealed class DrawingCanvas : Canvas
    {
        public DrawingCanvas()
        {
            ClipToBounds = true;
            Focusable = true;
            OriginalCursor = Cursors.Arrow;
            squareCursor = false;

            SelectBackgroundPen = new Pen(Brushes.White, 1);
            SelectPen = new Pen(Brushes.Black, 1) { DashStyle = new DashStyle(new double[] { 4 }, 0) };

            Loaded += delegate
            {
                Focus();
                drawViewer = this.FindParent<DrawingCanvasViewer>();
            };
        }

        #region 可视化

        private List<Visual> visuals = new List<Visual>();

        protected override int VisualChildrenCount => visuals.Count + Children.Count;

        protected override Visual GetVisualChild(int index)
        {
            if (index < visuals.Count)
                return visuals[index];
            else
                return Children[index - visuals.Count];
        }

        public void AddVisual(Visual visual)
        {
            visuals.Add(visual);

            AddVisualChild(visual);
            AddLogicalChild(visual);
        }

        public void Insert(int index, Visual visual)
        {
            visuals.Insert(index, visual);

            AddVisualChild(visual);
            AddLogicalChild(visual);
        }

        public void MovoToHead(Visual visual)
        {
            var index = visuals.IndexOf(visual);

            if (index <= 0)
                return;

            visuals.RemoveAt(index);
            visuals.Insert(0, visual);
        }

        public void DeleteVisual(Visual visual)
        {
            visuals.Remove(visual);

            RemoveVisualChild(visual);
            RemoveLogicalChild(visual);
        }

        public DrawingVisual GetVisual(Point point)
        {
            var hitResult = VisualTreeHelper.HitTest(this, point);
            return hitResult.VisualHit as DrawingVisual;
        }

        #endregion

        #region 依赖属性

        /// <summary>
        /// 画刷颜色
        /// </summary>
        public SolidColorBrush Brush
        {
            get => (SolidColorBrush)GetValue(BrushProperty);
            set => SetValue(BrushProperty, value);
        }
        public static readonly DependencyProperty BrushProperty = DependencyProperty.Register("Brush", typeof(SolidColorBrush), typeof(DrawingCanvas), new PropertyMetadata(Brushes.Black, OnBrushPropertyChanged));

        private static void OnBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((DrawingCanvas)d).UpdateCursor();
        }




        /// <summary>
        /// 画刷宽度
        /// </summary>
        public uint StrokeThickness
        {
            get => (uint)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(uint), typeof(DrawingCanvas), new PropertyMetadata(1u, OnStrokeThicknessPropertyChanged));

        private static void OnStrokeThicknessPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((DrawingCanvas)d).UpdateCursor();
        }



        /// <summary>
        /// 当前的画图工具
        /// </summary>
        public Type DrawingToolType
        {
            get => (Type)GetValue(DrawingToolTypeProperty);
            set => SetValue(DrawingToolTypeProperty, value);
        }

        public static readonly DependencyProperty DrawingToolTypeProperty = DependencyProperty.Register("DrawingToolType", typeof(Type), typeof(DrawingCanvas), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnDrawingToolTypePropertyChanged));

        private static void OnDrawingToolTypePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var drawing = (DrawingCanvas)d;

            if (!drawing.IsKeyboardFocused)
                drawing.Focus();
            drawing.UpdateCursor();
        }

        /// <summary>
        /// 文本大小
        /// </summary>
        public string FontText
        {
            get => (string)GetValue(FontTextProperty);
            set => SetValue(FontTextProperty, value);
        }
        public static readonly DependencyProperty FontTextProperty = DependencyProperty.Register("FontText", typeof(string), typeof(DrawingCanvas), new FrameworkPropertyMetadata(string.Empty));


        /// <summary>
        /// 文本大小
        /// </summary>
        public double FontSize
        {
            get => (double)GetValue(FontSizeProperty);
            set => SetValue(FontSizeProperty, value);
        }
        public static readonly DependencyProperty FontSizeProperty = TextElement.FontSizeProperty.AddOwner(typeof(DrawingCanvas), new FrameworkPropertyMetadata(12d, FrameworkPropertyMetadataOptions.Inherits));


        /// <summary>
        /// X轴缩放
        /// </summary>
        public double Zoom
        {
            get => (double)GetValue(ZoomProperty);
            set => SetValue(ZoomProperty, value);
        }
        public static readonly DependencyProperty ZoomProperty = DrawingCanvasViewer.ZoomProperty.AddOwner(typeof(DrawingCanvas), new FrameworkPropertyMetadata(1d, FrameworkPropertyMetadataOptions.Inherits, new PropertyChangedCallback(OnZoomPropertyChanged)));

        private static void OnZoomPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!double.IsNaN((double)e.NewValue))
                ((DrawingCanvas)d).UpdateCursor();
        }



        #endregion


        #region 鼠标键盘事件

        protected override void OnMouseEnter(MouseEventArgs e)
        {
            IDrawTool tool;

            var point = e.GetPosition(this);
            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.TouchId == 0 && tool.CanTouchEnter && (e.Handled = tool.OnTouchEnter(point)))
                    return;
            }
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            lastPoint = null;

            IDrawTool tool;

            var point = e.GetPosition(this);
            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.TouchId == 0 && tool.CanTouchLeave && (e.Handled = tool.OnTouchLeave(point)))
                    return;
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (!IsKeyboardFocused)
                Focus();

            if (canDragStart)
            {
                lastPoint = e.GetPosition(drawViewer);
                e.Handled = true;
                return;
            }

            IDrawTool tool;

            var point = e.GetPosition(this);
            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.CanTouchDown && (e.Handled = tool.OnTouchDown(0, point)))
                    return;
            }

            tool = CreateDrawingTool();

            if (tool != null && tool.CanTouchDown && (e.Handled = tool.OnTouchDown(0, point)))
                return;

            if (canDragStart)
            {
                lastPoint = e.GetPosition(this);
                e.Handled = true;
                return;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (canDragMove)
            {
                var drawPoint = e.GetPosition(drawViewer);
                var dx = lastPoint.Value.X - drawPoint.X;
                var dy = lastPoint.Value.Y - drawPoint.Y;
                drawViewer.ScrollBy(dx, dy);
                lastPoint = drawPoint;
                e.Handled = true;
                return;
            }

            var point = e.GetPosition(this);

            if (point.X < 0 || point.Y < 0 || point.X > ActualWidth || point.Y > ActualHeight)
                return;

            IDrawTool tool;

            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.TouchId == 0 && tool.CanTouchMove && (e.Handled = tool.OnTouchMove(e.GetPosition(this))))
                    return;
            }
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            lastPoint = null;

            IDrawTool tool;

            var point = e.GetPosition(this);
            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.TouchId == 0 && tool.CanTouchUp && (e.Handled = tool.OnTouchUp(point)))
                    return;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            IDrawTool tool;

            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.CanKeyDown && (e.Handled = tool.OnKeyDown(e.Key)))
                    return;
            }

            if (e.Key == Key.Space)
            {
                OriginalCursor = Cursors.Hand;
                squareCursor = false;
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            IDrawTool tool = GetLastWorkingDrawTool();

            if (tool != null && tool.CanKeyUp && (e.Handled = tool.OnKeyUp(e.Key)))
                return;

            if (e.Key == Key.Space)
                UpdateCursor();
        }

        #endregion

        #region 触摸事件

        protected override void OnTouchEnter(TouchEventArgs e)
        {
            IDrawTool tool;

            var point = e.GetTouchPoint(this).Position;
            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.TouchId == e.TouchDevice.Id && tool.CanTouchEnter && (e.Handled = tool.OnTouchEnter(point)))
                    return;
            }
        }

        protected override void OnTouchLeave(TouchEventArgs e)
        {
            lastPoint = null;

            IDrawTool tool = GetLastWorkingDrawTool();

            var point = e.GetTouchPoint(this).Position;
            if (tool != null && tool.TouchId == e.TouchDevice.Id && tool.CanTouchLeave && (e.Handled = tool.OnTouchLeave(point)))
                return;
        }

        protected override void OnTouchDown(TouchEventArgs e)
        {
            if (!IsKeyboardFocused)
                Focus();

            if (canDragStart)
            {
                lastPoint = e.GetTouchPoint(drawViewer).Position;
                e.Handled = true;
                return;
            }

            IDrawTool tool;

            var point = e.GetTouchPoint(this).Position;
            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                tool = workingDrawTools[i];

                if (tool.CanTouchDown && (e.Handled = tool.OnTouchDown(0, point)))
                    return;
            }

            tool = CreateDrawingTool();

            if (tool != null && tool.CanTouchDown && (e.Handled = tool.OnTouchDown(0, point)))
                return;

            if (canDragStart)
            {
                lastPoint = point;
                e.Handled = true;
                return;
            }
        }

        protected override void OnTouchMove(TouchEventArgs e)
        {
            if (canDragMove)
            {
                var drawPoint = e.GetTouchPoint(drawViewer).Position;
                var dx = lastPoint.Value.X - drawPoint.X;
                var dy = lastPoint.Value.Y - drawPoint.Y;
                drawViewer.ScrollBy(dx, dy);
                lastPoint = drawPoint;
                e.Handled = true;
                return;
            }

            var point = e.GetTouchPoint(this).Position;

            if (point.X < 0 || point.Y < 0 || point.X > ActualWidth || point.Y > ActualHeight)
                return;

            IDrawTool tool = GetLastWorkingDrawTool(); ;

            if (tool != null && tool.TouchId == 0 && tool.CanTouchMove && (e.Handled = tool.OnTouchMove(point)))
                return;
        }

        protected override void OnTouchUp(TouchEventArgs e)
        {
            lastPoint = null;

            IDrawTool tool = GetLastWorkingDrawTool();

            var point = e.GetTouchPoint(this).Position;
            if (tool != null && tool.TouchId == 0 && tool.CanTouchUp && (e.Handled = tool.OnTouchUp(point)))
                return;
        }

        #endregion

        #region 公开方法

        public void Clear()
        {
            foreach (var visual in visuals)
            {
                RemoveLogicalChild(visual);
                RemoveVisualChild(visual);
            }

            visuals.Clear();
            Children.Clear();
            //this.workingDrawTools.Clear();
        }

        public IEnumerable<DrawGeometryBase> GetDrawGeometries()
        {
            return visuals.OfType<DrawGeometryBase>().Where(q => q.IsFinish);
        }

        public void AddWorkingDrawTool(IDrawTool drawTool)
        {
            workingDrawTools.Add(drawTool);
        }

        public void DeleteWorkingDrawTool(IDrawTool drawTool)
        {
            workingDrawTools.Remove(drawTool);
        }

        /// <summary>
        /// 转为图片
        /// </summary>
        /// <param name="pixelWidth"></param>
        /// <param name="pixelHeight"></param>
        /// <param name="dpi"></param>
        /// <param name="image"></param>
        /// <returns></returns>
        public BitmapFrame ToBitmapFrame(int pixelWidth, int pixelHeight, Dpi dpi, ImageSource image = null)
        {
            var visual = GetDrawingVisual(pixelWidth, pixelHeight, dpi, image);

            if (visual == null)
                return null;

            var renderBitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi.DpiX, dpi.DpiY, PixelFormats.Pbgra32);
            renderBitmap.Render(visual);

            return BitmapFrame.Create(renderBitmap);
        }





        #endregion

        #region 私有方法
        private IDrawTool GetLastWorkingDrawTool()
        {
            for (var i = workingDrawTools.Count - 1; i >= 0; i--)
            {
                return workingDrawTools[i];
            }
            return null;
        }
        private IDrawTool CreateDrawingTool()
        {
            if (DrawingToolType != null)
                return (IDrawTool)Activator.CreateInstance(DrawingToolType, this);
            return null;
        }

        private void UpdateCursor()
        {
            OriginalCursor = GetLastWorkingDrawTool()?.Cursor;

            //switch (this.DrawingTool)
            //{
            //    case DrawToolType.Pointer:
            //        this.OriginalCursor = Cursors.Arrow;
            //        this.squareCursor = false;
            //        break;
            //    case DrawToolType.Text:
            //        this.OriginalCursor = Cursors.IBeam;
            //        this.squareCursor = false;
            //        break;
            //    default:
            //        if ((squareCursor && cursorLength == StrokeThickness && cursorZoom == Zoom) || Double.IsNaN(StrokeThickness) || Double.IsNaN(Zoom))
            //            break;
            //        var w = (UInt32)Math.Max(1, StrokeThickness * Zoom);
            //        var h = (UInt32)Math.Max(1, StrokeThickness * Zoom);
            //        var border = (UInt32)Math.Max(1, 2 * Math.Min(1, Zoom));
            //        this.OriginalCursor = DrawCursors.CreateBmpCursor(w, h, border, Brush);
            //        this.squareCursor = true;
            //        this.cursorLength = StrokeThickness;
            //        this.cursorZoom = Zoom;
            //        break;
            //}
        }

        private DrawingVisual GetDrawingVisual(int pixelWidth, int pixelHeight, Dpi dpi, ImageSource image = null)
        {
            var drawGeometries = GetDrawGeometries();


            var root = new DrawingVisual();

            var dc = root.RenderOpen();

            if (image != null)
                dc.DrawImage(image, new Rect(new Size(pixelWidth * dpi.Px2WpfX, pixelHeight * dpi.Px2WpfY)));

            foreach (var draw in drawGeometries)
            {
                dc.DrawDrawing(draw.Drawing);
            }

            dc.Close();

            return root;
        }

        #endregion

        #region 属性

        /// <summary>
        /// 画笔
        /// </summary>
        public Pen Pen => new Pen(Brush, StrokeThickness);
        /// <summary>
        /// 选择画笔
        /// </summary>
        public Pen SelectPen { get; }
        /// <summary>
        /// 选择底色画笔
        /// </summary>
        public Pen SelectBackgroundPen { get; }

        #endregion

        #region 字段

        /// <summary>
        /// 正在进行的画图工具
        /// </summary>
        private List<IDrawTool> workingDrawTools = new List<IDrawTool>();

        private Cursor originalCursor;
        /// <summary>
        /// 原始指针
        /// </summary>
        public Cursor OriginalCursor
        {
            get => originalCursor;
            set
            {
                if (originalCursor == value)
                    return;

                originalCursor = value;

                if (!handleCursor)
                    Cursor = value;
            }
        }

        /// <summary>
        /// 鼠标指针是否正在被控制
        /// </summary>
        public bool handleCursor;

        public bool squareCursor;
        public uint cursorLength;
        public double cursorZoom;

        private Point? lastPoint;
        private DrawingCanvasViewer drawViewer;
        private bool canDragStart => Cursor == Cursors.Hand && drawViewer != null;
        private bool canDragMove => canDragStart && lastPoint.HasValue;

        #endregion
    }
}
