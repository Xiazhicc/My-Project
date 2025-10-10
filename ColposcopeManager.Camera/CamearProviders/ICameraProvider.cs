using ColposcopeManager.Camera.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Camera.CamearProviders
{
    public interface ICameraProvider
    {
        FrameworkElement CameraControl { get; }
        /// <summary>
        /// 是否开启相机
        /// </summary>
        bool IsOpen { get; }
        /// <summary>
        /// 是否冻结
        /// </summary>
        bool IsCameraPause { get; set; }
        /// <summary>
        /// 是否正在录像
        /// </summary>
        bool IsRecording { get; }
       
        /// <summary>
        /// 相机丢失事件
        /// </summary>

        event EventHandler DeviceLostEvent;
        /// <summary>
        /// 获取放大倍数
        /// </summary>
        /// <returns></returns>
        Task<double> CameraMagnification();

        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <returns></returns>
        Task<bool> CloseCamera();
        
        
        /// <summary>
        /// 获取相机数量
        /// </summary>
        /// <returns></returns>
        int GetCameraCount();
        CameraInfo GetCameraInfo(string cameraName);

        /// <summary>
        /// 获取相机分辨率
        /// </summary>
        /// <param name="camera"></param>
        /// <returns></returns>
        List<VideoResolution> GetCameraResolutions(CameraInfo camera);

        /// <summary>
        /// 获取相机信息列表
        /// </summary>
        /// <returns></returns>
        List<CameraInfo> GetCameras();
        /// <summary>
        /// 获取拍照图片的实际宽度
        /// </summary>
        /// <returns></returns>
        Task<double> ImageRealWidth();



        /// <summary>
        /// 打开相机
        /// </summary>
        /// <returns></returns>
        Task<bool> OpenCamera(CameraSetting setting);
        
        /// <summary>
        /// 刷新
        /// </summary>
        /// <returns></returns>
        Task Refresh();
        
        /// <summary>
        /// 开始录制视频
        /// </summary>
        /// <param name="fileName"></param>
        bool StartVideoCapture(string fileName);
        /// <summary>
        /// 停止录制视频
        /// </summary>
        bool StopVideoCapture();
        /// <summary>
        /// 拍照
        /// </summary>
        /// <returns></returns>
        Task<BitmapSource> TakePhoto();
    }

}
