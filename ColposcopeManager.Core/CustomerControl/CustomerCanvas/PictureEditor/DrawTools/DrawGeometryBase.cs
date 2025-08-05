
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
    /// <summary>
    /// 画图几何图形基类
    /// </summary>
    public class DrawGeometryBase : DrawingVisual, IDrawTool
    {
        protected DrawingCanvas drawingCanvas;
        protected Geometry geometry;
        protected PathGeometry pathGeometry => (PathGeometry)geometry;






        protected Pen pen;
        protected Rect selectRect;
        public DrawGeometryBase(DrawingCanvas drawingCanvas)
        {
            this.drawingCanvas = drawingCanvas;
        }


        #region 属性

        public int TouchId { get; protected set; }

        public bool CanTouchEnter { get; protected set; }

        public bool CanTouchLeave { get; protected set; }

        public bool CanTouchDown { get; protected set; }

        public bool CanTouchMove { get; protected set; }

        public bool CanTouchUp { get; protected set; }

        public bool CanKeyDown { get; protected set; }

        public bool CanKeyUp { get; protected set; }

        public bool IsFinish { get; protected set; }

        public bool CanEdit { get; protected set; }

        public int Mode { get; protected set; }
        public Cursor Cursor => Cursors.Arrow;

        #endregion


        #region 鼠标键盘事件

        public virtual bool OnKeyDown(Key key) => false;

        public virtual bool OnKeyUp(Key key) => false;

        public virtual bool OnTouchDown(int touchId, Point point) => false;

        public virtual bool OnTouchEnter(Point point) => false;

        public virtual bool OnTouchLeave(Point point) => false;

        public virtual bool OnTouchMove(Point point) => false;

        public virtual bool OnTouchUp(Point point) => false;

        #endregion



        #region 绘图事件

        public virtual void Draw()
        {
            var dc = RenderOpen();
            dc.DrawGeometry(pen.Brush, null, geometry);
            dc.Close();
        }
        /// <summary>
        /// 橡皮擦
        /// </summary>
        /// <param name="erase"></param>
        /// <returns></returns>
        public virtual bool Erase(Geometry erase)
        {
            geometry = Geometry.Combine(geometry, erase, GeometryCombineMode.Exclude, null);
            Draw();
            if (geometry.IsEmpty())
                return true;
            return false;
        }
        /// <summary>
        /// 是否选中
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public virtual bool Select(Point point)
        {
            return geometry.FillContains(point);
        }
        /// <summary>
        /// 是否选中
        /// </summary>
        /// <param name="select"></param>
        /// <returns></returns>
        public virtual bool Select(Geometry select)
        {
            return !Geometry.Combine(geometry, select, GeometryCombineMode.Intersect, null).IsEmpty();
        }
        /// <summary>
        /// 选择
        /// </summary>
        /// <returns></returns>
        public virtual Rect Selected()
        {
            if (Mode == 1)
                return selectRect;

            Mode = 1;

            var dc = RenderOpen();

            dc.DrawGeometry(pen.Brush, null, geometry);

            selectRect = GetRenderBounds();

            dc.DrawRectangle(Brushes.Transparent, drawingCanvas.SelectBackgroundPen, selectRect);
            dc.DrawRectangle(null, drawingCanvas.SelectPen, selectRect);

            dc.Close();

            return selectRect;
        }
        /// <summary>
        /// 未选择
        /// </summary>

        public virtual void Unselected()
        {
            if (Mode == 0)
                return;

            Mode = 0;

            Draw();
        }

        protected virtual Rect GetRenderBounds()
        {
            return geometry.GetRenderBounds(drawingCanvas.SelectPen);
        }

        public virtual void Move(double dx, double dy)
        {
            if (geometry.Transform == null)
                geometry.Transform = new TranslateTransform(dx, dy);
            else
            {
                var translate = (TranslateTransform)geometry.Transform;
                translate.X += dx;
                translate.Y += dy;
            }

            if (Mode == 1)
            {
                Mode = 0;
                Selected();
            }
            else
                Draw();
        }

        public virtual void Edit() { }

        #endregion
    }
}
