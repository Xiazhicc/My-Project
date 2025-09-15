using ColposcopeManager.Camera.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Camera.Models
{
    public class CameraSetting
    {
        public string CameraName { get; set; }

        public string DeviceId { get; set; }

        public VideoResolution Resolution { get; set; }
    }
}
