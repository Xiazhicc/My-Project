using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools
{
    public sealed class EraseDrawTool : DrawGeometryBase
    {
        public EraseDrawTool(DrawingCanvas drawingCanvas) : base(drawingCanvas)
        {
            // 准备要处理的事件
            CanTouchDown = true;
        }

        #region 鼠标键盘事件

        public override bool OnTouchUp(Point point)
        {
            drawingCanvas.DeleteWorkingDrawTool(this);
            CanKeyDown = false;
            CanTouchMove = false;
            CanTouchUp = false;
            return true;
        }
        public override bool OnTouchDown(int touchId, Point point)
        {
            TouchId = touchId;
            drawingCanvas.AddWorkingDrawTool(this);
            var geometry1 = drawingCanvas.GetDrawGeometries();
            //geometry = new PathGeometry();
            // 创建橡皮擦几何
            var eraser = new EllipseGeometry(point, 20, 20);
            foreach (var geometry2 in geometry1)
            {
                geometry2.Erase(eraser);
            }
            CanTouchMove = true;
            CanTouchUp = true;
            return true;
        }

        public override bool OnTouchMove(Point point)
        {
            var geometry1 = drawingCanvas.GetDrawGeometries();
            //geometry = new PathGeometry();
            // 创建橡皮擦几何
            var eraser = new EllipseGeometry(point, 20, 20);
            foreach (var geometry2 in geometry1)
            {
                geometry2.Erase(eraser);
            }
            return true;
        }
        #endregion

        #region 绘图事件

        #endregion

        #region 私有方法

        #endregion

        #region 字段
        private double fontSize;
        private Typeface typeface;
        private Thickness padding;
        private TextBox textBox;
        private string text;
        private Point startPoint, textPoint;
        #endregion
    }
}
