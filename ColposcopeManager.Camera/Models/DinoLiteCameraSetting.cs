using ColposcopeManager.Camera.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Camera.Models
{
    public class DinoLiteCameraSetting: CameraSetting
    {
        public bool UseTouch { get; set; }
        public bool AutoExposure { get; set; }
        public LedStatus Led { get; set; } = LedStatus.Off;
        public int LedLevel { get; set; } = 6;
    }
}
