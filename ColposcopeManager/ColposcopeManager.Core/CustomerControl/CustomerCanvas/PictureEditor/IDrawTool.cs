using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor
{
    /// <summary>
    /// 绘制工具接口
    /// </summary>
    public interface IDrawTool
    {
        /// <summary>
        /// 触摸Id，用于分辨多点触摸，0表示鼠标
        /// </summary>
        int TouchId { get; }

        /// <summary>
        /// 是否可以处理鼠标进入事件
        /// </summary>
        bool CanTouchEnter { get; }

        /// <summary>
        /// 处理鼠标进入事件
        /// </summary>
        /// <param name="point">相对画布的点</param>
        /// <returns>事件是否已处理</returns>
        bool OnTouchEnter(Point point);

        /// <summary>
        /// 是否可以处理鼠标离开事件
        /// </summary>
        bool CanTouchLeave { get; }

        /// <summary>
        /// 处理鼠标离开事件
        /// </summary>
        /// <param name="point">相对画布的点</param>
        /// <returns>事件是否已处理</returns>
        bool OnTouchLeave(Point point);

        /// <summary>
        /// 是否可以处理鼠标按下事件
        /// </summary>
        bool CanTouchDown { get; }

        /// <summary>
        /// 执行鼠标按下事件
        /// </summary>
        /// <param name="touchId">触摸Id，用于分辨多点触摸，0表示鼠标</param>
        /// <param name="point">相对画布的点</param>
        /// <returns>事件是否已处理</returns>
        bool OnTouchDown(int touchId, Point point);

        /// <summary>
        /// 是否可以处理鼠标移动事件
        /// </summary>
        bool CanTouchMove { get; }

        /// <summary>
        /// 执行鼠标移动事件
        /// </summary>
        /// <param name="point">相对画布的点</param>
        /// <returns>事件是否已处理</returns>
        bool OnTouchMove(Point point);

        /// <summary>
        /// 是否可以处理鼠标弹起事件
        /// </summary>
        bool CanTouchUp { get; }

        /// <summary>
        /// 执行鼠标弹起事件
        /// </summary>
        /// <param name="point">相对画布的点</param>
        /// <returns>事件是否已处理</returns>
        bool OnTouchUp(Point point);

        /// <summary>
        /// 是否可以处理键盘按下事件
        /// </summary>
        bool CanKeyDown { get; }

        /// <summary>
        /// 处理键盘按下事件
        /// </summary>
        /// <param name="key"></param>
        /// <returns>事件是否已处理</returns>
        bool OnKeyDown(Key key);

        /// <summary>
        /// 是否可以处理键盘弹起事件
        /// </summary>
        bool CanKeyUp { get; }

        /// <summary>
        /// 处理键盘弹起事件
        /// </summary>
        /// <param name="key"></param>
        /// <returns>事件是否已处理</returns>
        bool OnKeyUp(Key key);

        /// <summary>
        /// 是否结束
        /// </summary>
        bool IsFinish { get; }

        /// <summary>
        /// 当前指针
        /// </summary>
        Cursor Cursor { get; }
        ///// <summary>
        ///// 画图工具类型
        ///// </summary>
        //DrawToolType DrawingToolType { get; }
    }
}
