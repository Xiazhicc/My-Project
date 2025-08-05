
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
    /// 直线
    /// </summary>
    public sealed class LineDrawTool : DrawGeometryBase
    {
        public LineDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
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
            if (startPoint == null) { return false; }
            var start = startPoint.Value;

            if ((start - point).Length < pen.Thickness)
                return true;

            var dc = RenderOpen();

            var figure = pathGeometry.Figures[0];
            var line = new LineSegment(point, true);

            if (endPoint.HasValue)
                figure.Segments[0] = line;
            else
                figure.Segments.Add(line);

            endPoint = point;

            dc.DrawGeometry(null, pen, geometry);
            dc.Close();

            return true;
        }

        #endregion


        #region 字段

        private Point? startPoint, endPoint;

        #endregion
    }
}
