
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools
{
    /// <summary>
    /// 矩形
    /// </summary>
    public sealed class RectangleDrawTool : DrawGeometryBase
    {
        public RectangleDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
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

                var line = new LineSegment(new Point(bottomRight.Value.X, topLeft.Value.Y), true);
                figure.Segments.Add(line);

                line = new LineSegment(bottomRight.Value, true);
                figure.Segments.Add(line);

                line = new LineSegment(new Point(topLeft.Value.X, bottomRight.Value.Y), true);
                figure.Segments.Add(line);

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

                var figure = new PathFigure { StartPoint = point, IsClosed = true };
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

            if ((startPoint - point).Length > pen.Thickness)
            {
                bottomRight = point;
                dc.DrawRectangle(null, pen, new Rect(startPoint, point));
            }

            dc.Close();

            return true;
        }

        #endregion


        #region 字段

        private Point? topLeft, bottomRight;

        #endregion
    }
}
