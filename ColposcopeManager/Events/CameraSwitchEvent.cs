using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Events
{
    /// <summary>
    /// 相机开关事件
    /// True 开 False 关
    /// </summary>
    public class CameraSwitchEvent : PubSubEvent<bool>
    {
    }
}
