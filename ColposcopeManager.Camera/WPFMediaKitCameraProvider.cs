//using MAX.Framework.Logger;
//using ColposcopeManager.Camera.Enums;
//using ColposcopeManager.Camera.Utils;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using static ColposcopeManager.Camera.Utils.DNXHelper;
//using System.Windows.Interop;
//using System.Windows.Media.Imaging;
//using System.Windows.Media;
//using System.Windows;
//using WPFMediaKit.DirectShow.Controls;
//using System.Drawing.Imaging;
//using System.Drawing;
//using System.IO;

//namespace ColposcopeManager.Camera
//{
//    public class WPFMediaKitCameraProvider : CameraServiceProviderBase
//    {
//        private EventCallback MicroTouchFire;



//        private VideoCaptureElement cameraElement;
//        public override FrameworkElement CameraControl => cameraElement;

//        public WPFMediaKitCameraProvider()
//        {
//            Initialize();
//        }
//        public WPFMediaKitCameraProvider(CameraSetting setting) : base(setting)
//        {

//        }

//        protected override void Initialize()
//        {
//            cameraElement = new VideoCaptureElement();
//            cameraElement.BeginInit();
//            cameraElement.EnableSampleGrabbing = true;
//            cameraElement.NewVideoSample += CameraElement_NewVideoSample;
//            cameraElement.EndInit();
//            base.Initialize();

//        }
//        protected override void InitializeConfig()
//        {
//            CameraIndex = 0;
//            DNXHelper.SetVideoDeviceIndex(CameraIndex);

//            if (_setting.UseTouch)
//                OpenMicroTouch();
//            else
//                CloseMicroTouch();
//            if (_setting.AutoExposure)
//                OpenAutoExposure();
//            else
//                CloseAutoExposure();
//            OpenLed(_setting.Led);

//        }


//        /// <summary>
//        /// 触摸触发事件
//        /// </summary>
//        protected override void DNXHelper_MicroTouchFire()
//        {
//            base.DNXHelper_MicroTouchFire();
//        }
//        protected override void VideoFrame()
//        {

//        }
//        /// <summary>
//        ///  视频流图片帧
//        /// </summary>
//        /// <param name="sender"></param>
//        /// <param name="e"></param>
//        private void CameraElement_NewVideoSample(object sender, WPFMediaKit.DirectShow.MediaPlayers.VideoSampleArgs e)
//        {
//            if (IsRecording)
//            {

//                Task.Run(() =>
//                {
//                    using (MemoryStream ms = new MemoryStream())
//                    {
//                        e.VideoFrame.Save(ms, ImageFormat.Png);
//                        byte[] imageData = ms.ToArray();
//                        AddFrame(imageData);
//                    }
//                });

//            }
//        }


//        public override Task Refresh()
//        {
//            MultimediaUtil.RefreshVideoInputDevices();
//            return base.Refresh();
//        }

//        /// <summary>
//        /// 获取相机数量
//        /// </summary>
//        /// <returns></returns>
//        public override int GetCameraCount()
//        {
//            return MultimediaUtil.VideoInputDevices.Length;

//        }

//        public override List<CameraInfo> GetCameras()
//        {
//            List<CameraInfo> infoList = new List<CameraInfo>();
//            var count = GetCameraCount();
//            for (int i = 0; i < count; i++)
//            {
//                infoList.Add(new CameraInfo()
//                {
//                    Name = MultimediaUtil.VideoInputNames[i],
//                });
//            }
//            return infoList;
//        }


//        /// <summary>
//        /// 打开相机
//        /// </summary>
//        /// <returns></returns>
//        public override async Task<bool> OpenCamera()
//        {
//            try
//            {
//                MultimediaUtil.RefreshVideoInputDevices();
//                var devList = MultimediaUtil.VideoInputDevices;

//                if (devList.Length > 0)
//                {
//                    var dev = devList[0];
//                    InitializeConfig();



//                    cameraElement.LoadedBehavior = WPFMediaKit.DirectShow.MediaPlayers.MediaState.Manual;
//                    cameraElement.VideoCaptureDevice = devList[0]; // 选择第一个摄像头设备
//                    if (_setting.Resolution.Width > 0 && _setting.Resolution.Height > 0)
//                    {
//                        cameraElement.DesiredPixelWidth = _setting.Resolution.Width;
//                        cameraElement.DesiredPixelHeight = _setting.Resolution.Height;
//                    }
//                    else
//                    {
//                        var resolutions = cameraElement.GetResolutions();
//                        if (resolutions.Count > 0)
//                        {
//                            var reItem = resolutions.Last();
//                            cameraElement.DesiredPixelWidth = reItem.Width;
//                            cameraElement.DesiredPixelHeight = reItem.Height;
//                        }
//                    }
//                    cameraElement.Play();
//                }
//                IsOpen = true;
//                return await Task.FromResult(true);
//            }
//            catch (Exception ex)
//            {
//                NLogger.Instance.Error(ex, "OpenCamera");
//                return await Task.FromResult(false);
//            }
//        }


//        /// <summary>
//        /// 关闭相机
//        /// </summary>
//        /// <returns></returns>
//        public override async Task<bool> CloseCamera()
//        {
//            try
//            {


//                cameraElement.Stop();
//                if (CameraIndex > -1)
//                {
//                    CloseLed();
//                    CloseAutoExposure();
//                    CloseMicroTouch();
//                }
//                CameraIndex = -1;
//                DNXHelper.SetVideoDeviceIndex(CameraIndex);
//                IsOpen = false;

//                return await Task.FromResult(true);
//            }
//            catch
//            {
//                return await Task.FromResult(false);
//            }
//        }


//        public override Task<BitmapSource> TakePhoto()
//        {
//            D3DImage d3d = cameraElement.CloneSingleFrameD3DImage();
//            var bmp = ConvertD3DImageToBitmapSource(d3d);
//            return Task.FromResult(bmp);

//        }

//        private BitmapSource ConvertD3DImageToBitmapSource(D3DImage d3dImage)
//        {
//            if (d3dImage == null)
//            {
//                return null;
//            }


//            int width = d3dImage.PixelWidth;
//            int height = d3dImage.PixelHeight;

//            RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Default);
//            DrawingVisual dv = new DrawingVisual();
//            using (DrawingContext dc = dv.RenderOpen())
//            {
//                dc.DrawImage(d3dImage, new Rect(0, 0, width, height));
//            }
//            rtb.Render(dv);

//            return rtb;
//        }

//        /// <summary>
//        /// 开始视频捕获
//        /// </summary>
//        public override void StartVideoCapture(string fileName)
//        {
//            //160*120
//            //320*240
//            //640*480
//            //1280*1024
//            base.StartVideoCapture(fileName);
//        }

//        /// <summary>
//        /// 停止视频捕获
//        /// </summary>
//        public override void StopVideoCapture()
//        {
//            base.StopVideoCapture();
//        }



//        #region Settings




//        //public void OpenRGB()
//        //{
//        //    dlV.FreezeAWB(0, 1);
//        //}

//        //public void CloseRGB()
//        //{
//        //    dlV.FreezeAWB(0, 0);
//        //}

//        //public void SetRGB(int r, int g, int b)
//        //{

//        //    if (dlV.GetAWBR(0) != r)
//        //    {
//        //        dlV.SetAWBR(0, r);
//        //    }

//        //    if (dlV.GetAWBG(0) != g)
//        //    {
//        //        dlV.SetAWBG(0, g);
//        //    }

//        //    if (dlV.GetAWBB(0) != b)
//        //    {
//        //        dlV.SetAWBB(0, b);
//        //    }
//        //}

//        //public void SetR(int r)
//        //{
//        //    dlV.SetAWBR(0, r);
//        //}

//        //public void SetG(int g)
//        //{
//        //    dlV.SetAWBG(0, g);
//        //}

//        //public void SetB(int b)
//        //{
//        //    dlV.SetAWBB(0, b);
//        //}



//        /// <summary>
//        /// 设置视频尺寸大小
//        /// </summary>
//        /// <param name="width"></param>
//        /// <param name="height"></param>
//        /// <returns></returns>
//        public override Task<bool> SetVideoFormat(int width, int height)
//        {
//            IsOpen = false;
//            cameraElement.Stop();
//            cameraElement.DesiredPixelWidth = width;
//            cameraElement.DesiredPixelHeight = height;
//            cameraElement.Play();
//            IsOpen = true;
//            return Task.FromResult(true);
//        }

//        public override List<VideoResolution> GetCameraResolutions(CameraInfo camera)
//        {
//            List<VideoResolution> resolutions = new List<VideoResolution>();
//            return resolutions;
//        }



//        #endregion

//    }
//}
