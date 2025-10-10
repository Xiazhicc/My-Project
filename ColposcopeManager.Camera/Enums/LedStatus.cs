using System;

namespace ColposcopeManager.Camera.Enums
{

    [Flags]
    public enum LedStatus
    {
        Off = 16,
        Led1 = 1,
        Led2 = 2,
        Led3 = 4,
        Led4 = 8,
    }

}
