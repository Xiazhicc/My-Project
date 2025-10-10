using ColposcopeManager.Core.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Configs
{
    /// <summary>
    /// 单例
    /// </summary>
    public interface ISingletonDependency
    {
    }
    public interface IAppConfig : ISingletonDependency
    {
        T GetValue<T>(string key, T defaultValue = default(T));
    }
    /// <summary>
    /// APP配置
    /// </summary>
    public class AppConfig : IAppConfig
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public static string EquipmentNumber { get; set; }
        public static string HospitalName { get; set; }
        /// <summary>
        /// 设备位置
        /// </summary>
        public static string EquipmentLocation { get; set; }
        /// <summary>
        /// SyncTelediagnosisSleepTime 轮询等待时间
        /// </summary>
        public static int SyncTelediagnosisSleepTime { get; set; }
        /// <summary>
        /// 脚踏对应键盘
        /// </summary>
        public static string PedalSwitch { get; set; }
        /// <summary>
        /// 视频展示窗口在二屏，如果小于0则不分屏，如果分屏则填写分屏屏幕的ID号
        /// </summary>
        public static int LiveVideoWindow { get; set; }
        public static bool HasHair { get; set; }
        /// <summary>
        ///  终毛临界值
        /// </summary>
        public static double TerminalHairThreshold { get; set; }
        /// <summary>
        /// 多镜头 镜头宽度
        /// </summary>
        public static int ListCamerasWidth { get; set; }
        /// <summary>
        /// 系统版本
        /// </summary>
        public static string Version
        {
            get
            {
                return FileVersionInfo.GetVersionInfo(System.Reflection.Assembly.GetEntryAssembly().Location).FileVersion;
            }
        }
        public static string ConnectionString { get; private set; }
        /// <summary>
        /// 远程诊断Url
        /// </summary>
        public static string TelediagnosisUrl { get; private set; }
        /// <summary>
        /// 同步远程诊断Url
        /// </summary>
        public static string SyncTelediagnosisUrl { get; private set; }
        /// <summary>
        /// 是否调试模式
        /// </summary>
        public static bool OpenAppDebugger { get; internal set; }
        /// <summary>
        /// 是否Debugger模式
        /// </summary>
        public static bool IsDebugger =>
#if DEBUGER
            true;
#else
            false;
#endif
        public static bool LoggerDebug
        {
            get; private set;
        }
        /// <summary>
        /// 是否打开远程诊断
        /// </summary>
        public static bool OpenTelediagnosis { get; set; }
        /// <summary>
        /// 是否自动清理临时文件夹，默认开启。
        /// </summary>
        public static bool IsAutoClearTempFiles { get; set; } = true;
        /// <summary>
        /// 是否是多镜头 
        /// </summary>
        public static bool IsCameras { get; set; } = true;
        /// <summary>
        /// 是否展示镜头
        /// </summary>
        public static bool ShowCameraSelect { get; set; } = true;
        /// <summary>
        /// 保存图片到本地路径
        /// </summary>
        public static string ImageSavePath { get; set; } = "C:\\Test";
        /// <summary>
        /// 图片备份路径
        /// </summary>
        public static string ImageBackupPath { get; set; }
        /// <summary>
        /// 是否保存原始图片
        /// </summary>
        public static bool IsSaveOriginalImage { get; set; }
        /// <summary>
        /// 未操作时x分钟后退出
        /// </summary>
        public static int LogionOutMinute { get; set; }
        public static string PortName { get; set; } = "COM1";
        public static int BaudRate { get; set; } = 38400;

        #region 数据库
        /// <summary>
        /// 是否自动备份数据库
        /// </summary>
        public static bool IsAutoBackupDataBase { get; set; }
        /// <summary>
        /// 数据库备份路径
        /// </summary>
        public static string DataBaseBackupPath { get; set; }
        /// <summary>
        /// 备份时间间隔
        /// </summary>
        public static string DataBaseBackupInterval { get; set; }
        public static string NextDataBaseBackupTime { get; set; }
        #endregion

        #region 打印机
        /// <summary>
        /// 打印机名称
        /// </summary>
        public static string Print_PrinterName { get; set; } = "";
        /// <summary>
        /// 打印 诊断模板
        /// </summary>
        public static string Print_Diagnose_Template { get; set; } = Path.Combine(UtilsCommon.BasePath, "Resources/PrintTemplates", "Diagnose.frx");
        public static string Print_DiagnoseHair_Template { get; set; } = Path.Combine(UtilsCommon.BasePath, "Resources/PrintTemplates", "DiagnoseHair.frx");
        /// <summary>
        /// 是否显示打印预览
        /// </summary>
        public static bool Print_IsShowPreview { get; set; } = true;
        #endregion

        #region 相机
        /// <summary>
        /// 摄像头名称
        /// </summary>
        public static string Camera_Name { get; set; }

        /// <summary>
        /// 是否使用触摸拍照
        /// </summary>
        public static bool Camera_UseTouch { get; set; }
        /// <summary>
        /// 分辨率
        /// </summary>
        public static string Camera_Resolution { get; set; }= "1920x1080";
        /// <summary>
        /// 自动曝光
        /// </summary>
        public static bool Carmera_AutoExposure { get; set; }
        /// <summary>
        /// LED状态 开关
        /// </summary>
        public static int Carmera_LEDStaus { get; set; }
        /// <summary>
        /// 亮度等级
        /// </summary>
        public static int Carmera_LEDLevel { get; set; }

        /// <summary>
        /// 摄像头名称 T
        /// </summary>
        public static string Camera_T_Name { get; set; }
        /// <summary>
        /// 分辨率 T
        /// </summary>
        public static string Camera_T_Resolution { get; set; }
        #endregion

        #region AI

        /// <summary>
        /// 是否显示AI诊断
        /// </summary>
        public static bool EnableAI { get; internal set; } = true;
        /// <summary>
        /// 是否显示AI诊断
        /// </summary>
        public static bool HasAiDiagnose { get; internal set; } = true;

        #region 匹配图
        /// <summary>
        /// AI服务器路径
        /// </summary>
        public static string AI_SimilarityMatch_ServerPath { get; set; }
        /// <summary>
        /// 服务地址
        /// </summary>
        public static string AI_SimilarityMatch_ServerUrl { get; set; }
        /// <summary>
        /// AI模型路径
        /// </summary>
        public static string AI_SimilarityMatch_ImageTemplatePath { get; set; }
        /// <summary>
        /// 自动运行AI服务器
        /// </summary>
        public static bool AI_SimilarityMatch_AutoRunServer { get; set; }
        #endregion

        public T GetValue<T>(string key, T defaultValue = default)
        {
            return AppConfigHelper.GetAppConfig<T>(key, defaultValue);
        }
        #endregion
    }
}
