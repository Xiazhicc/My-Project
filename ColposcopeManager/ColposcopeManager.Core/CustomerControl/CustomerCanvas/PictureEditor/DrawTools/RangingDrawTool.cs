
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using ColposcopeManager.Core.Utils;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools
{
    /// <summary>
    /// 直尺
    /// </summary>
    public sealed class RangingDrawTool : DrawGeometryBase
    {
        public RangingDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
        {

            // 准备要处理的事件
            CanTouchDown = true;
        }

        #region 鼠标键盘事件

        public override bool OnTouchLeave(Point point)
        {
            if (!endPoint.HasValue || (startPoint.Value - endPoint.Value).Length < pen.Thickness)
                drawingCanvas.DeleteVisual(this);
            else
            {
                var textGeometry = formattedText.BuildGeometry(textPoint);
                textGeometry.Transform = new RotateTransform(angle, center.X, center.Y);
                geometry = geometry.GetWidenedPathGeometry(pen);
                geometry = Geometry.Combine(geometry, textGeometry, GeometryCombineMode.Union, null);

                Draw();
            }

            drawingCanvas.DeleteWorkingDrawTool(this);

            IsFinish = true;

            CanKeyDown = false;
            CanTouchMove = false;
            CanTouchLeave = false;

            if (TouchId == 0 && drawingCanvas.IsMouseCaptured)
                drawingCanvas.ReleaseMouseCapture();

            return true;
        }

        public override bool OnTouchDown(int touchId, Point point)
        {
            TouchId = touchId;

            if (!startPoint.HasValue)
            {
                drawingCanvas.AddWorkingDrawTool(this);

                pen = drawingCanvas.Pen;

                fontSize = drawingCanvas.FontSize;
                typeface = new Typeface(new FontFamily("Microsoft YaHei UI,Tahoma"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

                dpi = DpiHelper.GetDpiFromVisual(drawingCanvas);

                startPoint = point;

                geometry = new PathGeometry();

                var figure = new PathFigure();
                pathGeometry.Figures.Add(figure);

                CanTouchMove = true;

                if (TouchId != 0 || !drawingCanvas.CaptureMouse())
                    CanTouchLeave = true;

                drawingCanvas.AddVisual(this);

                return true;
            }
            else
                return OnTouchLeave(point);
        }

        public override bool OnTouchMove(Point point)
        {
            var start = startPoint.Value;

            if ((start - point).Length < drawingCanvas.StrokeThickness)
                return true;

            var dc = RenderOpen();

            endPoint = point;

            var x = Math.Abs(point.X - start.X) / Dpi.Cm2Wpf;
            var y = Math.Abs(point.Y - start.Y) / Dpi.Cm2Wpf;
            var len = Math.Sqrt(x * x + y * y);
            var text = (len * 10).ToString("0.00") + "mm";

            formattedText = new FormattedText(
                text,
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                typeface,
                fontSize,
                pen.Brush);

            center = new Point((start.X + point.X) / 2, (start.Y + point.Y) / 2);
            var width = text.Length * fontSize / 2;     // 文字宽度
            textPoint = new Point(center.X - width / 2, center.Y - fontSize * 1.2 - pen.Thickness);     // 文字左上角，1.2倍行高

            double? k = null;       // 斜率

            if (start.X == point.X)
                angle = start.Y > point.Y ? 90 : -90;
            else
            {
                k = (point.Y - start.Y) / (point.X - start.X);
                angle = Math.Atan(k.Value) / Math.PI * 180;
            }

            dc.PushTransform(new RotateTransform(angle, center.X, center.Y));
            dc.DrawText(formattedText, textPoint);
            dc.Pop();

            var tangentK = k.HasValue ? -1 / k : null;
            var tangentLen = pen.Thickness + fontSize * 1.2;

            if (tangentK.HasValue)
            {
                var offsetX1 = Math.Sqrt(tangentLen * tangentLen / (1 + tangentK.Value * tangentK.Value)) * (angle > 0 ? 1 : -1);

                tangent1.X = offsetX1 + start.X;
                tangent1.Y = start.Y + offsetX1 * tangentK.Value;

                tangent2.X = offsetX1 + point.X;
                tangent2.Y = point.Y + offsetX1 * tangentK.Value;
            }
            else
            {
                tangent1.X = start.X + (angle == 90 ? tangentLen : -tangentLen);
                tangent1.Y = start.Y;

                tangent2.X = point.X + (angle == 90 ? tangentLen : -tangentLen);
                tangent2.Y = point.Y;
            }

            var figure = pathGeometry.Figures[0];
            figure.StartPoint = tangent1;
            figure.Segments.Clear();

            var line = new LineSegment(start, true) { IsSmoothJoin = true };
            figure.Segments.Add(line);
            line = new LineSegment(point, true) { IsSmoothJoin = true };
            figure.Segments.Add(line);
            line = new LineSegment(tangent2, true) { IsSmoothJoin = true };
            figure.Segments.Add(line);

            dc.DrawGeometry(null, pen, geometry);
            dc.Close();

            return true;
        }

        #endregion

        #region 字段

        private Point? startPoint, endPoint;
        private Point center, textPoint, tangent1, tangent2;
        private double fontSize;
        private Typeface typeface;
        private FormattedText formattedText;
        private double angle;
        private Dpi dpi;

        #endregion
    }
}
