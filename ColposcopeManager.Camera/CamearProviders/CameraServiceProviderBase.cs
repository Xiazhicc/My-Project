using ColposcopeManager.Camera.Models;
using ColposcopeManager.Camera.Services;
using ColposcopeManager.Camera.Utils;
using ColposcopeManager.Core.Logger;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Camera.CamearProviders
{

    public abstract class CameraServiceProviderBase : ICameraProvider
    {

        public event EventHandler DeviceLostEvent;



        /// <summary>
        /// 是否已开启摄像头
        /// </summary>
        public bool IsOpen { get; protected set; }
        /// <summary>
        /// 是否正在录制
        /// </summary>
        public bool IsRecording { get; protected set; }

        public virtual FrameworkElement CameraControl { get; }

        protected CameraSetting _setting;
        protected ScreenRecorderTool ScreenRecorder;

        protected Guid Id { get; }
        public bool IsCameraPause { get ; set ; } = false;

        public CameraServiceProviderBase()
        {
            Id = Guid.NewGuid();
            UsbEventWatcher UsbEventWatcher = new UsbEventWatcher();
            UsbEventWatcher.UsbDeviceRemoved += UsbEventWatcher_UsbDeviceRemoved;
            UsbEventWatcher.UsbDeviceAdded += UsbEventWatcher_UsbDeviceAdded;
            Initialize();

        }
        private void UsbEventWatcher_UsbDeviceAdded(object sender, UsbDevice e)
        {
            //Debug.WriteLine("插入 " + e.ToString());
        }

        private void UsbEventWatcher_UsbDeviceRemoved(object sender, UsbDevice e)
        {
            DeviceLostEvent?.Invoke(this, null);
        }
        protected virtual void Initialize()
        {

        }


        /// <summary>
        /// 获取相机数量
        /// </summary>
        /// <returns></returns>
        public abstract int GetCameraCount();

        /// <summary>
        /// 获取设备列表
        /// </summary>
        /// <returns></returns>
        public abstract List<CameraInfo> GetCameras();

        /// <summary>
        /// 获取相机信息
        /// </summary>
        /// <param name="cameraName"></param>
        /// <returns></returns>
        public abstract CameraInfo GetCameraInfo(string cameraName);
        /// <summary>
        /// 获取相机信息
        /// </summary>
        /// <param name="cameraName"></param>
        /// <returns></returns>
        public abstract CameraInfo GetCameraInfoForId(string deviceId);

        /// <summary>
        /// 获取相机分辨率
        /// </summary>
        /// <returns></returns>
        public abstract List<VideoResolution> GetCameraResolutions(CameraInfo camera);






        public virtual Task Refresh()
        {
            return Task.CompletedTask;
        }
        public virtual Task<double> CameraMagnification(){

            return Task.FromResult(0.0);   
         }


        /// <summary>
        /// 打开相机前
        /// </summary>
        /// 
        protected virtual Task<bool> OpenCameraBefore()
        {
            return Task.FromResult(true);
        }
        /// <summary>
        /// 打开相机前
        /// </summary>
        /// 
        protected virtual Task<bool> OpenCameraBeforeForId()
        {
            return Task.FromResult(true);
        }
         protected virtual Task<bool> OpenWideAngleBeforeForId()
        {
            return Task.FromResult(true);
        }



        /// <summary>
        /// 打开相机
        /// </summary>
        /// <returns></returns>
        public virtual async Task<bool> OpenCamera(CameraSetting setting)
        {
            _setting = setting;

            IsOpen = GetCameraInfo(_setting.CameraName) != null;

            if (IsOpen)
            {
                IsOpen = await OpenCameraBefore();
            }
            return await Task.FromResult(IsOpen);

        } 
        public virtual async Task<bool> OpenCameraForId(CameraSetting setting)
        {
            _setting = setting;

            IsOpen = GetCameraInfoForId(_setting.DeviceId) != null;

            if (IsOpen)
            {
                IsOpen = await OpenCameraBeforeForId();
            }
            return await Task.FromResult(IsOpen);

        }   
        public virtual async Task<bool> OpenWideAngleCameraForId(CameraSetting setting)
        {
            _setting = setting;

            IsOpen = GetCameraInfoForId(_setting.DeviceId) != null;

            if (IsOpen)
            {
                IsOpen = await OpenWideAngleBeforeForId();
            }
            return await Task.FromResult(IsOpen);

        }

        /// <summary>
        /// 关闭相机前
        /// </summary>
        /// <returns></returns>
        protected virtual async Task<bool> CloseCameraBefore()
        {
            return await Task.FromResult(true);
        }

        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <returns></returns>
        public virtual async Task<bool> CloseCamera()
        {
            if (await CloseCameraBefore())
            {
                IsOpen = false;
                return await Task.FromResult(true);
            }
            else
            {
                return await Task.FromResult(false);
            }
        }

        /// <summary>
        /// 拍照
        /// </summary>
        /// <returns></returns>
        public abstract Task<BitmapSource> TakePhoto();
        /// <summary>
        /// 获取拍照图片的实际宽度
        /// </summary>
        /// <returns></returns>
        public abstract Task<double> ImageRealWidth();





        /// <summary>
        /// 开始视频捕获
        /// </summary>
        public virtual bool StartVideoCapture(string fileName)
        {
            try
            {
                if (IsOpen)
                {
                    ScreenRecorder = new ScreenRecorderTool(new VideoRecordingOptions
                    {
                        OutputPath = fileName,
                        FPS = 20,
                        Width = _setting.Resolution.Width,
                        Height = _setting.Resolution.Height,
                    });
                    ScreenRecorder.StartRecording();
                    IsRecording = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error(ex);
            }
            return false;

        }


        protected void AddFrame(byte[] frame)
        {
            if (IsRecording && ScreenRecorder.IsRecording)
            {
                ScreenRecorder.AddFrame(frame);
            }
        }


        /// <summary>
        /// 停止视频捕获
        /// </summary>
        public virtual bool StopVideoCapture()
        {
            try
            {
                if (IsOpen)
                {
                    ScreenRecorder.StopRecording();
                    return true;
                }
            }
            finally
            {
                IsRecording = false;
            }
            return false;
        }





    }

}
