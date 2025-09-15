using ColposcopeManager.Camera.Enums;
using ColposcopeManager.Camera.Models;
using ColposcopeManager.Camera.Utils;
using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using static ColposcopeManager.Camera.Utils.DNXHelper;

namespace ColposcopeManager.Camera.CamearProviders
{
    /// <summary>
    /// DinoLite相机服务提供程序
    /// </summary>
    public class DinoLiteCameraProvider : FlashCapCameraProvider
    {

        private EventCallback MicroTouchFire;
        /// <summary>
        /// 触碰按钮事件
        /// </summary>
        public event EventHandler TouchPressed;
        /// <summary>
        /// 获取放大倍数
        /// </summary>
        /// <returns></returns>
        public override async Task<double> CameraMagnification()
        {
            try
            {
               return await Task.FromResult(GetAMR());
            }
            catch (Exception ex)
            {
                NLogger.Instance.Debug($"-------------GetAMR获取失败---{ex}------");
            }
            return await Task.FromResult(0.0);
        }
        /// <summary>
        /// 获取拍照图片的实际宽度
        /// </summary>
        /// <returns></returns>
        public override async Task<double> ImageRealWidth()
        {
            try
            {
               double amr = GetAMR();
               amr = double.Parse(amr.ToString("0.00"));
               double x = FOVx(CameraIndex, GetAMR());
               return await Task.FromResult(FOVx(CameraIndex, GetAMR()));
            }
            catch (Exception ex)
            {
                NLogger.Instance.Debug($"-------------ImageRealWidth获取失败---{ex}------");
            }
            return await Task.FromResult(0.0);
        }
        private DinoLiteCameraSetting _dlSetting
        {
            get
            {
                return (DinoLiteCameraSetting)_setting;
            }
        }

        //摄像头索引
        protected int CameraIndex = -1; // 摄像头索引，0表示第一个摄像头，1表示第二个摄像头，以此类推。

        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }





        protected override void Initialize()
        {
            base.Initialize();

            MicroTouchFire += DNXHelper_MicroTouchFire;
        }








        protected override async Task<bool> OpenCameraBefore()
        {
            try
            {
                int count = GetCameraCount();
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)//获取摄像头索引
                    {
                        string name = Marshal.PtrToStringUni(DNXHelper.GetVideoDeviceName(i));
                        if (name == AppConfig.Camera_Name)
                        {
                            CameraIndex = i;
                        }
                    }
                    DNXHelper.SetVideoDeviceIndex(CameraIndex);
                    DNXHelper.SetEventCallback(MicroTouchFire);

                    if (_dlSetting.UseTouch)
                        OpenMicroTouch();
                    else
                        CloseMicroTouch();
                    if (_dlSetting.AutoExposure)
                        OpenAutoExposure();
                    else
                        CloseAutoExposure();
                    OpenLed(_dlSetting.Led);
                    SetLEDLevel(_dlSetting.LedLevel);
                }
                return await base.OpenCameraBefore();
            }
            catch(Exception ex)
            {
                NLogger.Instance.Debug($"-------------DinoLiteCameraProvider---OpenCameraBefore---{ex}------");
                return false;
            }
        }
        protected override async Task<bool> OpenCameraAfter()
        {
            try
            {
                int count = GetCameraCount();
                if (count > 0)
                {
                    OpenLed(_dlSetting.Led);
                }
                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                NLogger.Instance.Debug($"-------------DinoLiteCameraProvider---OpenCameraAfter---{ex}------");
                return await Task.FromResult(false);
            }
        }
        protected override async Task<bool> OpenCameraBeforeForId()
        {
            try
            {
                int count = GetCameraCount();
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)//获取摄像头索引
                    {
                        string deviceId = Marshal.PtrToStringUni(DNXHelper.GetDeviceId(i));
                        if (deviceId.Contains(_dlSetting.DeviceId))
                        {
                            CameraIndex = i;
                        }
                    }
                    DNXHelper.SetVideoDeviceIndex(CameraIndex);
                    DNXHelper.SetEventCallback(MicroTouchFire);

                    if (_dlSetting.UseTouch)
                        OpenMicroTouch();
                    else
                        CloseMicroTouch();
                    if (_dlSetting.AutoExposure)
                        OpenAutoExposure();
                    else
                        CloseAutoExposure();
                    OpenLed(_dlSetting.Led);
                    SetLEDLevel(_dlSetting.LedLevel);
                }
                return await base.OpenCameraBeforeForId();
            }
            catch (Exception ex)
            {
                NLogger.Instance.Debug($"-------------DinoLiteCameraProvider------{ex}------");
                return false;
            }
        }
        protected override async Task<bool> OpenWideAngleBeforeForId()
        {
            try
            {
                return await base.OpenCameraBeforeForId();
            }
            catch (Exception ex)
            {
                NLogger.Instance.Debug($"-------------OpenWideAngleBeforeForId------{ex}------");
                return false;
            }
        }
        protected override async Task<bool> OpenCameraAfterById()
        {
            try
            {
                int count = GetCameraCount();
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)//获取摄像头索引
                    {
                        string deviceId = Marshal.PtrToStringUni(DNXHelper.GetDeviceId(i));
                        if (deviceId.Contains(_dlSetting.DeviceId))
                        {
                            CameraIndex = i;
                        }
                    }
                    //DNXHelper.SetVideoDeviceIndex(CameraIndex);
                    //DNXHelper.SetEventCallback(MicroTouchFire);

                    if (_dlSetting.UseTouch)
                        OpenMicroTouch();
                    else
                        CloseMicroTouch();
                    if (_dlSetting.AutoExposure)
                        OpenAutoExposure();
                    else
                        CloseAutoExposure();
                    OpenLed(_dlSetting.Led);
                }
                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                NLogger.Instance.Debug($"-------------DinoLiteCameraProvider------{ex}------");
                return false;
            }
        }

        protected override Task<bool> CloseCameraBefore()
        {
            try
            {
                if (CameraIndex > -1)
                {
                    CloseLed();
                    CloseAutoExposure();
                    CloseMicroTouch();
                    CameraIndex = -1;
                    DNXHelper.SetVideoDeviceIndex(CameraIndex);
                }
                return Task.FromResult(true);
            }
            catch { return Task.FromResult(false); }
        }


        #region DinoLite
        /// <summary>
        /// 触摸触发事件
        /// </summary>
        protected virtual void DNXHelper_MicroTouchFire()
        {
            TouchPressed?.Invoke(null, null);
        }



        public bool OpenMicroTouch()
        {
            return EnableMicroTouch(true);
        }
        public bool CloseMicroTouch()
        {
            try
            {
                //关闭触摸功能
                return EnableMicroTouch(false);
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error(ex);
                return false;
            }
        }
        /// <summary>
        /// 打开LED
        /// </summary>
        /// <returns></returns>
        public bool OpenLed()
        {
            SetFLCSwitch(CameraIndex, 15);
            SetLEDLevel(_dlSetting.LedLevel);
            return true;
        }
        /// <summary>
        /// 关闭LED
        /// </summary>
        /// <returns></returns>
        public bool CloseLed()
        {
            SetFLCSwitch(CameraIndex, 16);
            return true;
        } 
        public double GetAMR()
        {
            double x = DNXHelper.GetAMR(CameraIndex);
            Console.WriteLine(DNXHelper.GetAMR(CameraIndex));
           return DNXHelper.GetAMR(CameraIndex);
        }
        /// <summary>
        /// 设置LED亮度
        /// </summary>
        /// <param name="level"></param>
        public void SetLEDLevel(int level)
        {
            if (level < 0) level = 0;
            if (level > 6) level = 6;
            SetFLCLevel(CameraIndex, level);
        }
        /// <summary>
        /// 打开LED
        /// </summary>
        /// <param name="ledLocation"></param>
        /// <returns></returns>
        public bool OpenLed(LedStatus ledLocation)
        {
            SetFLCSwitch(CameraIndex, (int)ledLocation);
            return true;
        }
        /// <summary>
        /// 开启自动曝光
        /// </summary>
        public void OpenAutoExposure()
        {
            SetAutoExposure(CameraIndex, 1);
        }

        /// <summary>
        /// 关闭自动曝光
        /// </summary>
        public void CloseAutoExposure()
        {
            SetAutoExposure(CameraIndex, 0);
        }

        /// <summary>
        /// 获取曝光值
        /// </summary>
        /// <returns></returns>
        public int GetExposure()
        {
            return (int)GetExposureValue(CameraIndex);
        }

        /// <summary>
        /// 设置曝光值 16-220
        /// </summary>
        /// <param name="exposureTime"></param>
        public void SetExposureValue(int v)
        {
            DNXHelper.SetExposureValue(CameraIndex, v, 0);


            //SetAETarget
        }


        #endregion

    }
}
