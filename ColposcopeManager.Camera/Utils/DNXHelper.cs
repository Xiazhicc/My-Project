using System;
using System.Collections.Generic;
using System.Configuration.Assemblies;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Camera.Utils
{
    /// <summary>
    /// 调用镜头
    /// </summary>
    internal class DNXHelper
    {
        private static string file = "DNX64.dll";
        static DNXHelper(){
            Assembly assembly = Assembly.GetExecutingAssembly();

            // 获取程序集所在的目录路径
            string directory = Path.GetDirectoryName(assembly.Location);
            // 拼接x.dll的绝对路径
            string dllPath = Path.Combine(directory, "DNX64.dll");
            //Assembly.LoadFile(dllPath);
        }
        /// <summary>
        /// 微触开关
        /// </summary>
        /// <param name="bEnableMT"></param>
        /// <returns></returns>
        [DllImport("DNX64.dll")] public static extern bool EnableMicroTouch(bool bEnableMT);
        [DllImport("DNX64.dll")] public static extern double FOVx(int deviceIndex, double dMag);
        [DllImport("DNX64.dll")] public static extern bool Init();
        /// <summary>
        /// 查找配置参数
        /// </summary>
        /// <param name="deviceIndex"></param>
        /// <returns></returns>
        [DllImport("DNX64.dll")] public static extern long GetConfig(int deviceIndex);
        [DllImport("DNX64.dll")] public static extern IntPtr GetDeviceIDA(int deviceIndex);
        [DllImport("DNX64.dll")] public static extern IntPtr GetDeviceId(int deviceIndex);
        [DllImport("DNX64.dll")] public static extern IntPtr GetVideoDeviceName(int deviceIndex);

        [DllImport("DNX64.dll")] public static extern void SetLEDState(int deviceIndex, int nLedStatus);
        [DllImport("DNX64.dll")] public static extern long GetVideoProcAmp(int valueIndex);
        [DllImport("DNX64.dll")]
        public static extern long GetVideoProcAmpValueRange(int valueIndex, out long Min, out long Max, out long Step, out long Defalut);
        [DllImport("DNX64.dll")] public static extern long GetAETarget(int valueIndex);
        [DllImport("DNX64.dll")] public static extern long GetAutoExposure(int valueIndex);
        [DllImport("DNX64.dll")] public static extern double GetAMR(int valueIndex);
        [DllImport("DNX64.dll")] public static extern long GetExposureValue(int deviceIndex);
        [DllImport("DNX64.dll")] public static extern int GetVideoDeviceCount();
        [DllImport("DNX64.dll")] public static extern int GetVideoDeviceIndex();

        [DllImport("DNX64.dll")] public static extern void SetLensInitPos(int deviceIndex);
        [DllImport("DNX64.dll")] public static extern void SetLensPos(int deviceIndex, int Value);
        [DllImport("DNX64.dll")]
        public static extern long GetLensPosLimits(int valueIndex, out long UpperLmt, out int LowerLmt);
        [DllImport("DNX64.dll")] public static extern void SetVideoProcAmp(int deviceIndex, int newValue);

        [DllImport("DNX64.dll")] public static extern void SetAETarget(int deviceIndex, int newValue);
        [DllImport("DNX64.dll")] public static extern void SetAutoExposure(int deviceIndex, int newValue);
        [DllImport("DNX64.dll")] public static extern void SetAXILevel(int deviceIndex, int nAxiLevel);
        [DllImport("DNX64.dll")] public static extern void SetFLCLevel(int deviceIndex, int nFLCLevel);
        [DllImport("DNX64.dll")] public static extern void SetFLCSwitch(int deviceIndex, int nMode);
        [DllImport("DNX64.dll")] public static extern void SetVideoDeviceIndex(int deviceIndex);
        [DllImport("DNX64.dll")] public static extern void SetExposureValue(int deviceIndex, int Value, int Mode);
        [DllImport("DNX64.dll")] public static extern void SetEventCallback(EventCallback MTEventCB);
        [DllImport("DNX64.dll")] public static extern void SetEFLC(int DeviceIndex, int Quadrant, int Value);
        [DllImport("DNX64.dll")] public static extern int GetWiFiImage(char[] filename);
        [DllImport("DNX64.dll")] public static extern bool GetWiFiVideoCaps(out int Count, short[] width, short[] height);
        [DllImport("DNX64.dll")] public static extern int SetWiFiVideoRes(long width, long height);

        [DllImport("DNX64.dll")]
        public static extern void SetLensFinePos(int deviceIndex, int Value);
        [DllImport("DNX64.dll")]
        public static extern long GetLensFinePosLimits(int valueIndex, out long UpperLmt, out int LowerLmt);
        [DllImport("DNX64.dll")]
        public static extern void SetAimpointLevel(int deviceIndex, int nAimpointLevel);

        public delegate void EventCallback();


    }
}
