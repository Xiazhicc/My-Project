
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools
{
    /// <summary>
    /// 文本
    /// </summary>
    public sealed class TextDrawTool : DrawGeometryBase
    {
        public TextDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
        {

            // 准备要处理的事件
            CanTouchDown = true;
        }

        #region 鼠标键盘事件

        public override bool OnTouchDown(int touchId, Point point)
        {
            TouchId = touchId;
            if (!string.IsNullOrWhiteSpace(drawingCanvas.FontText))
            {
                drawingCanvas.AddWorkingDrawTool(this);
                drawingCanvas.AddVisual(this);

                startPoint = point;
                pen = new Pen(drawingCanvas.Brush, 1);

                fontSize = drawingCanvas.FontSize;
                typeface = new Typeface(new FontFamily("Microsoft YaHei UI,Tahoma"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

                padding = new Thickness(pen.Thickness * 3);
                minWidth = minHeight = fontSize * 2 + pen.Thickness * 8;
                OnTextBoxLostFocus(null, null);
            }
            else if (!IsFinish && drawingCanvas.GetVisual(point) is TextDrawTool textDrawTool)
            {
                textDrawTool.TouchId = TouchId;
                textDrawTool.Edit();

                IsFinish = true;
                CanTouchDown = false;
            }
            else if (textBox == null)
            {
                drawingCanvas.AddWorkingDrawTool(this);
                drawingCanvas.AddVisual(this);

                startPoint = point;
                pen = new Pen(drawingCanvas.Brush, 1);

                fontSize = drawingCanvas.FontSize;
                typeface = new Typeface(new FontFamily("Microsoft YaHei UI,Tahoma"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

                padding = new Thickness(pen.Thickness * 3);
                minWidth = minHeight = fontSize * 2 + pen.Thickness * 8;

                AddTextBox();
            }
            else
                OnTextBoxLostFocus(null, null);

            return true;
        }

        #endregion

        #region 绘图事件

        public override void Draw()
        {
            var dc = RenderOpen();
            dc.DrawRectangle(Brushes.Transparent, null, selectRect);
            dc.DrawGeometry(pen.Brush, null, geometry);
            dc.Close();
        }

        public override bool Select(Point point)
        {
            return selectRect.Contains(point);
        }

        public override bool Select(Geometry select)
        {
            var rect = select.GetRenderBounds(drawingCanvas.SelectPen);
            return selectRect.IntersectsWith(rect);
        }

        protected override Rect GetRenderBounds()
        {
            return selectRect;
        }

        public override void Move(double dx, double dy)
        {
            startPoint.X += dx;
            startPoint.Y += dy;

            selectRect.Location = startPoint;

            base.Move(dx, dy);
        }

        public override void Edit()
        {
            if (Mode == 2)
                return;

            Mode = 2;

            drawingCanvas.AddWorkingDrawTool(this);

            IsFinish = false;
            CanTouchDown = true;
            CanEdit = false;

            AddTextBox();
        }

        #endregion

        #region 私有方法

        private void AddTextBox()
        {
            textBox = new TextBox
            {
                Background = Brushes.Transparent,
                Foreground = pen.Brush,
                BorderThickness = new Thickness(),
                Padding = padding,
                FontFamily = new FontFamily("Microsoft YaHei UI,Tahoma"),
                FontSize = fontSize,
                Style = null,
                FocusVisualStyle = null,
                AcceptsReturn = true,
                AcceptsTab = true,
                MinWidth = minWidth,
                MinHeight = minHeight,
                Text = text
            };
            textBox.Loaded += OnTextBoxLoaded;
            textBox.SizeChanged += OnTextBoxSizeChanged;
            textBox.LostFocus += OnTextBoxLostFocus;

            textBox.SelectionStart = textBox.Text.Length;

            Canvas.SetLeft(textBox, startPoint.X + pen.Thickness);
            Canvas.SetTop(textBox, startPoint.Y + pen.Thickness);

            drawingCanvas.Children.Add(textBox);
        }

        private void OnTextBoxLoaded(object sender, RoutedEventArgs e)
        {
            textBox.Focus();

            var ch = (ContentControl)textBox.Template.FindName("PART_ContentHost", textBox);

            var tf = ((Visual)ch.Content).TransformToAncestor(textBox);
            var offset = tf.Transform(new Point());

            textPoint.X = startPoint.X + offset.X + pen.Thickness;
            textPoint.Y = startPoint.Y + offset.Y + pen.Thickness;
        }

        private void OnTextBoxSizeChanged(object sender, SizeChangedEventArgs e)
        {
            actualWidth = e.NewSize.Width;
            actualHeight = e.NewSize.Height;

            selectRect = new Rect(startPoint, new Size(actualWidth + pen.Thickness * 2, actualHeight + pen.Thickness * 2));

            var dc = RenderOpen();
            dc.DrawRectangle(Brushes.Transparent, pen, selectRect);
            dc.Close();
        }

        private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            drawingCanvas.Focus();
            if (textBox != null)
            {
                textBox.Loaded -= OnTextBoxLoaded;
                textBox.SizeChanged -= OnTextBoxSizeChanged;
                textBox.LostFocus -= OnTextBoxLostFocus;
                drawingCanvas.Children.Remove(textBox);
                text = textBox.Text;
            }
            else
            {
                text = drawingCanvas.FontText;
                textPoint.X = startPoint.X - pen.Thickness;
                textPoint.Y = startPoint.Y - pen.Thickness;
            }
            if (string.IsNullOrWhiteSpace(text))
                drawingCanvas.DeleteVisual(this);
            else
            {
                var formattedText = new FormattedText(text,
                    System.Globalization.CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight,
                    typeface,
                    fontSize,
                    pen.Brush, 1);
                geometry = formattedText.BuildGeometry(textPoint).GetFlattenedPathGeometry();
                Draw();
            }
            drawingCanvas.DeleteWorkingDrawTool(this);
            IsFinish = true;
            CanTouchDown = false;
            CanEdit = true;
            textBox = null;
        }

        #endregion

        #region 字段

        private double fontSize;
        private Typeface typeface;
        private Thickness padding;
        private TextBox textBox;
        private string text;
        private Point startPoint, textPoint;
        private double minWidth, minHeight, actualWidth, actualHeight;

        #endregion
    }
}
