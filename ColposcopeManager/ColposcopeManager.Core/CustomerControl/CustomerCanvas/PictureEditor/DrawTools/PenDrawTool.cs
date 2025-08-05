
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
    /// 画笔
    /// </summary>
    public sealed class PenDrawTool : DrawGeometryBase
    {
        public PenDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
        {
            // 准备要处理的事件
            CanTouchDown = true;
        }

        #region 鼠标键盘事件

        public override bool OnTouchDown(int touchId, Point point)
        {
            TouchId = touchId;

            drawingCanvas.AddWorkingDrawTool(this);
            drawingCanvas.AddVisual(this);
            drawingCanvas.handleCursor = true;

            CanTouchDown = false;

            pen = drawingCanvas.Pen;

            points.Add(point);

            geometry = new PathGeometry();

            var figure = new PathFigure { StartPoint = point };
            pathGeometry.Figures.Add(figure);

            CanTouchMove = true;
            CanTouchUp = true;

            if (TouchId != 0 || !drawingCanvas.CaptureMouse())
                CanTouchLeave = true;

            return true;
        }

        public override bool OnTouchMove(Point point)
        {
            if ((point - points.Last()).Length < pen.Thickness)
                return true;

            points.Add(point);

            var figure = pathGeometry.Figures[0];
            var line = new LineSegment(point, true) { IsSmoothJoin = true };
            figure.Segments.Add(line);

            var dc = RenderOpen();
            dc.DrawGeometry(null, pen, geometry);
            dc.Close();

            return true;
        }

        public override bool OnTouchUp(Point point)
        {
            if (points.Count < 2)
                drawingCanvas.DeleteVisual(this);
            else
            {
                geometry = geometry.GetWidenedPathGeometry(pen);
                Draw();
            }

            drawingCanvas.DeleteWorkingDrawTool(this);

            IsFinish = true;

            CanTouchMove = false;
            CanTouchUp = false;
            CanTouchLeave = false;

            if (TouchId == 0 && drawingCanvas.IsMouseCaptured)
                drawingCanvas.ReleaseMouseCapture();

            drawingCanvas.handleCursor = false;

            return true;
        }

        #endregion


        #region 字段

        private List<Point> points = new List<Point>();

        #endregion
    }
}
