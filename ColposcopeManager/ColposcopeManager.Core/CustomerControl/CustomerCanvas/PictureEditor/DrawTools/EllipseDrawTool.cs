
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools
{
    public sealed class EllipseDrawTool : DrawGeometryBase
    {
        public EllipseDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
        {
            // 准备要处理的事件
            CanTouchDown = true;
        }

        #region 鼠标键盘事件

        public override bool OnKeyDown(Key key)
        {
            if (key != Key.LeftShift || !bottomRight.HasValue)
                return false;

            return OnTouchMove(bottomRight.Value);
        }

        public override bool OnKeyUp(Key key)
        {
            if (key != Key.LeftShift || !bottomRight.HasValue)
                return false;

            return OnTouchMove(bottomRight.Value);
        }

        public override bool OnTouchLeave(Point point)
        {
            if (!bottomRight.HasValue)
                drawingCanvas.DeleteVisual(this);
            else
            {
                var figure = pathGeometry.Figures[0];
                figure.StartPoint = new Point(topLeft.Value.X, center.Y);

                var clockwise = bottomRight.Value.X > topLeft.Value.X ? SweepDirection.Clockwise : SweepDirection.Counterclockwise;
                var arc = new ArcSegment(new Point(bottomRight.Value.X, center.Y), new Size(radiusX, radiusY), 0, false, clockwise, true);
                figure.Segments.Add(arc);

                arc = new ArcSegment(figure.StartPoint, new Size(radiusX, radiusY), 0, false, clockwise, true);
                figure.Segments.Add(arc);

                geometry = geometry.GetWidenedPathGeometry(pen);
                Draw();
            }

            drawingCanvas.DeleteWorkingDrawTool(this);

            IsFinish = true;

            CanTouchDown = false;
            CanTouchMove = false;
            CanTouchLeave = false;
            CanKeyDown = false;
            CanKeyUp = false;

            if (TouchId == 0 && drawingCanvas.IsMouseCaptured)
                drawingCanvas.ReleaseMouseCapture();

            return true;
        }

        public override bool OnTouchDown(int touchId, Point point)
        {
            TouchId = touchId;

            if (!topLeft.HasValue)
            {
                drawingCanvas.AddWorkingDrawTool(this);

                pen = drawingCanvas.Pen;

                topLeft = point;

                geometry = new PathGeometry();

                var figure = new PathFigure { IsClosed = true };
                pathGeometry.Figures.Add(figure);

                CanTouchMove = true;
                CanKeyDown = true;
                CanKeyUp = true;

                if (TouchId != 0 || !drawingCanvas.CaptureMouse())
                    CanTouchLeave = true;

                drawingCanvas.AddVisual(this);
            }
            else
                return OnTouchLeave(point);

            return true;
        }

        public override bool OnTouchMove(Point point)
        {
            var dc = RenderOpen();

            var startPoint = topLeft.Value;

            if (Keyboard.IsKeyDown(Key.LeftShift))
            {
                var len = Math.Min(Math.Abs(point.X - startPoint.X), Math.Abs(point.Y - startPoint.Y));
                point = new Point(startPoint.X + (point.X > startPoint.X ? len : -len), startPoint.Y + (point.Y > startPoint.Y ? len : -len));
            }

            if ((startPoint - point).Length <= pen.Thickness)
            {
                dc.Close();
                return true;
            }

            bottomRight = point;

            radiusX = (point.X - startPoint.X) / 2;
            radiusY = (point.Y - startPoint.Y) / 2;
            center.X = startPoint.X + radiusX;
            center.Y = startPoint.Y + radiusY;

            radiusX = Math.Abs(radiusX);
            radiusY = Math.Abs(radiusY);

            dc.DrawEllipse(null, pen, center, radiusX, radiusY);
            dc.Close();

            return true;
        }

        #endregion


        #region 字段

        private Point? topLeft, bottomRight;
        private double radiusX, radiusY;
        private Point center;

        #endregion
    }
}
