using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools
{
    /// <summary>
    /// 箭头
    /// </summary>
    public sealed class ArrowDrawTool : DrawGeometryBase
    {
        public ArrowDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
        {

            // 准备要处理的事件
            CanTouchDown = true;
        }

        #region 鼠标键盘事件

        public override bool OnTouchLeave(Point point)
        {
            if (!endPoint.HasValue)
                drawingCanvas.DeleteVisual(this);
            else
            {
                geometry = geometry.GetWidenedPathGeometry(pen);
                Draw();
            }

            if (TouchId == 0 && drawingCanvas.IsMouseCaptured)
                drawingCanvas.ReleaseMouseCapture();

            drawingCanvas.DeleteWorkingDrawTool(this);

            IsFinish = true;

            CanKeyDown = false;
            CanTouchMove = false;
            CanTouchLeave = false;

            return true;
        }

        public override bool OnTouchDown(int touchId, Point point)
        {
            TouchId = touchId;

            if (!startPoint.HasValue)
            {
                drawingCanvas.AddWorkingDrawTool(this);

                pen = drawingCanvas.Pen;

                startPoint = point;

                geometry = new PathGeometry();

                var figure = new PathFigure { StartPoint = point };
                pathGeometry.Figures.Add(figure);
                figure = new PathFigure();
                pathGeometry.Figures.Add(figure);

                arrowPoints = new Point[2];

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
            var dc = RenderOpen();
            var start = startPoint.Value;

            if ((point - start).Length <= pen.Thickness * 6)
            {
                dc.Close();
                return true;
            }

            var figure = pathGeometry.Figures[0];

            var line = new LineSegment(point, true);

            if (endPoint.HasValue)
                figure.Segments[0] = line;
            else
                figure.Segments.Add(line);

            figure = pathGeometry.Figures[1];

            arrowPoints[0] = point;
            double? k = null;       // 斜率
            var len = pen.Thickness * 6;

            if (start.X != point.X)
                k = (point.Y - start.Y) / (point.X - start.X);

            if (k.HasValue)
            {
                var angle = Math.Atan(k.Value) / Math.PI * 180;
                var center = new Point();
                var offsetX = Math.Sqrt(len * len / (k.Value * k.Value + 1)) * (point.X > start.X ? -1 : 1);

                center.X = point.X + offsetX;
                center.Y = point.Y + offsetX * k.Value;

                len /= 2;
                k = -1 / k;

                offsetX = Math.Sqrt(len * len / (k.Value * k.Value + 1)) * (angle > 0 ? 1 : -1);

                arrowStartPoint.X = center.X + offsetX;
                arrowStartPoint.Y = center.Y + offsetX * k.Value;

                arrowPoints[1].X = center.X - offsetX;
                arrowPoints[1].Y = center.Y - offsetX * k.Value;
            }
            else
            {
                if (start.Y > point.Y)
                {
                    // 箭头向上
                    arrowStartPoint.X = point.X - len / 2;
                    arrowPoints[1].X = point.X + len / 2;
                    arrowStartPoint.Y = arrowPoints[1].Y = point.Y + len;
                }
                else
                {
                    arrowStartPoint.X = point.X + len / 2;
                    arrowPoints[1].X = point.X - len / 2;
                    arrowStartPoint.Y = arrowPoints[1].Y = point.Y - len;
                }
            }

            figure.StartPoint = arrowStartPoint;
            var polyLine = new PolyLineSegment(arrowPoints, true);

            if (endPoint.HasValue)
                figure.Segments[0] = polyLine;
            else
                figure.Segments.Add(polyLine);

            endPoint = point;

            dc.DrawGeometry(null, pen, geometry);
            dc.Close();

            return true;
        }

        #endregion

        #region 字段

        private Point? startPoint, endPoint;
        private Point arrowStartPoint;
        private Point[] arrowPoints;

        #endregion
    }
}
