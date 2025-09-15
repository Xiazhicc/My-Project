using ColposcopeManager.Camera.Models;
using ColposcopeManager.Core.Logger;
using FlashCap;
using SkiaImageView;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Camera.CamearProviders
{
    public class FlashCapCameraProvider : CameraServiceProviderBase
    {
        private List<CaptureDeviceDescriptor> _deviceList = new List<CaptureDeviceDescriptor>();
        private CaptureDeviceDescriptor Device;
        private byte[] _bitmapDataBuff;
        public override FrameworkElement CameraControl => _sKImageView;
        protected SKImageView _sKImageView;


        private CaptureDevice captureDevice;
        /// <summary>
        /// 分辨率
        /// </summary>
        private VideoCharacteristics Characteristics;

        protected override void Initialize()
        {
            _sKImageView = new SKImageView();
            _sKImageView.Stretch = System.Windows.Media.Stretch.Fill;
            GetDevices();
            base.Initialize();
        }
        /// <summary>
        /// 获取相机设备列表
        /// </summary>

        protected virtual void GetDevices()
        {
            _deviceList.Clear();
            var devices = new CaptureDevices();
            foreach (CaptureDeviceDescriptor descriptor in devices.EnumerateDescriptors().
               Where(d => d.Characteristics.Length >= 1))
            {
                if (descriptor.Name == "Default")
                {
                    continue;
                }
                _deviceList.Add(descriptor);
            }

        }

        public override int GetCameraCount()
        {
            return _deviceList.Count;
        }
        public override List<CameraInfo> GetCameras()
        {
            return _deviceList.Select(a => new CameraInfo { Name = a.Name, DeviceId = a.Identity.ToString() }).ToList();
        }

        protected CaptureDeviceDescriptor GetCameraDevice(string cameraName)
        {
            if (string.IsNullOrEmpty(cameraName)) return null;
            if (_deviceList.Count == 0) return null;
            var dev = _deviceList.FirstOrDefault(a => a.Name.ToLower() == cameraName.ToLower());
            if (dev != null)
            {
                return dev;
            }
            return null;
        }
        protected CaptureDeviceDescriptor GetCameraDeviceForId(string deviceId)
        {
            if (string.IsNullOrEmpty(deviceId)) return null;
            if (_deviceList.Count == 0) return null;
            var dev = _deviceList.FirstOrDefault(a => a.Identity.ToString() == deviceId);
            if (dev != null)
            {
                return dev;
            }
            return null;
        }
        public override CameraInfo GetCameraInfo(string cameraName)
        {
            var dev = GetCameraDevice(cameraName);
            if (dev != null)
            {
                return new CameraInfo { Name = dev.Name, DeviceId = dev.Identity.ToString() };
            }
            
            return null;
        } 
        public override CameraInfo GetCameraInfoForId(string deviceId)
        {
            var dev = GetCameraDeviceForId(deviceId);
            if (dev != null)
            {
                return new CameraInfo { Name = dev.Name, DeviceId = dev.Identity.ToString() };
            }
            
            return null;
        }
        /// <summary>
        /// 获取分辨率
        /// </summary>
        /// <param name="camera"></param>
        /// <returns></returns>
        public override List<VideoResolution> GetCameraResolutions(CameraInfo camera)
        {
            List<VideoResolution> resolutions = new List<VideoResolution>();
            foreach (var cameraItem in _deviceList)
            {
                if (cameraItem.Name == camera.Name && cameraItem.Identity.ToString() == camera.DeviceId)
                {
                    foreach (var itemCharasteristic in cameraItem.Characteristics)
                    {
                        var item = new VideoResolution(itemCharasteristic.Width, itemCharasteristic.Height);
                        if (!resolutions.Contains(item))
                        {
                            resolutions.Add(item);
                        }
                    }
                }
            }
            return resolutions;
        }

        public override async Task Refresh()
        {
            await CloseCamera();
            GetDevices();
            await base.Refresh();
        }
        protected override async Task<bool> OpenCameraBeforeForId()
        {
            try
            {
                Device = GetCameraDeviceForId(_setting.DeviceId);
                if (Device != null)
                {
                    Characteristics = Device.Characteristics.Where(a => a.PixelFormat == PixelFormats.YUYV).Last();
                    if (_setting.Resolution.Width > 0 && _setting.Resolution.Height > 0)
                    {
                        foreach (VideoCharacteristics item in Device.Characteristics)
                        {
                            if (item.PixelFormat == PixelFormats.YUYV && item.Width == _setting.Resolution.Width && item.Height == _setting.Resolution.Height)
                            {
                                Characteristics = item;
                                break;
                            }
                        }
                    }
                    captureDevice = await Device.OpenAsync(Characteristics, OnPixelBufferArrivedAsync);
                    return await Task.FromResult(true);
                }

            }
            catch (Exception ex)
            {
                NLogger.Instance.Error($"-------------OpenCameraBefore------------{ex}");
            }
            return await Task.FromResult(false);
        }


        protected override async Task<bool> OpenCameraBefore()
        {
            try
            {
                Device = GetCameraDevice(_setting.CameraName);
                if (Device != null)
                {
                    Characteristics = Device.Characteristics.Where(a => a.PixelFormat == PixelFormats.YUYV).Last();
                    if (_setting.Resolution.Width > 0 && _setting.Resolution.Height > 0)
                    {
                        foreach (VideoCharacteristics item in Device.Characteristics)
                        {
                            if (item.PixelFormat == PixelFormats.YUYV && item.Width == _setting.Resolution.Width && item.Height == _setting.Resolution.Height)
                            {
                                Characteristics = item;
                                break;
                            }
                        }
                    }
                    captureDevice = await Device.OpenAsync(Characteristics, OnPixelBufferArrivedAsync);
                    return  await Task.FromResult(true);
                }

            }
            catch (Exception ex)
            {
                NLogger.Instance.Error($"-------------OpenCameraBefore------------{ex}");
            }
            return await Task.FromResult(false);
        }
        protected virtual async Task<bool> OpenCameraAfter()
        {
            return await Task.FromResult(false);
        }
        protected virtual async Task<bool> OpenCameraAfterById()
        {
            return await Task.FromResult(false);
        }

        public override async Task<bool> OpenCamera(CameraSetting setting)
        {
            var ret = await base.OpenCamera(setting);
            if (ret)
            {
                try
                {
                    await captureDevice.StartAsync();
                    await OpenCameraAfter();
                }
                catch
                {
                    ret = false;
                }
            }
            return ret;
        }
        public override async Task<bool> OpenCameraForId(CameraSetting setting)
        {
            var ret = await base.OpenCameraForId(setting);
            if (ret)
            {
                try
                {
                    await captureDevice.StartAsync();
                    await OpenCameraAfterById();
                }
                catch
                {
                    ret = false;
                }
            }
            return ret;
        }
        public override async Task<bool> OpenWideAngleCameraForId(CameraSetting setting)
        {
            var ret = await base.OpenWideAngleCameraForId(setting);
            if (ret)
            {
                try
                {
                    await captureDevice.StartAsync();
                }
                catch
                {
                    ret = false;
                }
            }
            return ret;
        }

        public override async Task<bool> CloseCamera()
        {
            try
            {
                if (captureDevice != null)
                {
                    await captureDevice?.StopAsync();
                }
                await base.CloseCamera();
                return true;
            }
            catch
            {
                return false;
            }
        }
        private SKBitmap TemporaryBitmap;
        /// <summary>
        /// 显示图像
        /// </summary>
        /// <param name="bufferScope"></param>
        protected void OnPixelBufferArrivedAsync(PixelBufferScope bufferScope)
        {
            ArraySegment<byte> image = bufferScope.Buffer.ReferImage();
            _bitmapDataBuff = image.ToArray();

            var bitmap = SKBitmap.Decode(image);
            //bitmap = new SKBitmap(bitmap.Width, bitmap.Height);
            //using (SKCanvas canvas = new SKCanvas(bitmap))
            //{
            //    // 创建一个SKPaint对象，用于指定文本样式
            //    using (SKPaint paint = new SKPaint())
            //    {
            //        paint.Color = SKColors.Red;
            //        paint.TextSize = 24;

            //        // 在位图上绘制文本
            //        canvas.DrawText("Hello", 10, 30, paint);
            //    }
            //}
            if (IsCameraPause && TemporaryBitmap == null)
            {
                TemporaryBitmap = bitmap;
            }
            else if (!IsCameraPause)
            {
                TemporaryBitmap = null;
            }
            bufferScope.ReleaseNow();
            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                //_sKImageView.Source = Image;
                // Update a bitmap.
                if (null!= TemporaryBitmap)
                {
                    _sKImageView.OnBitmapChanged(TemporaryBitmap);
                }
                else
                {
                    _sKImageView.OnBitmapChanged(bitmap);
                }

                //this.Image = bitmap;
            });
            if (IsRecording)
            {
                base.AddFrame(_bitmapDataBuff);
            }
        }
        /// <summary>
        /// 拍照
        /// </summary>
        /// <returns></returns>
        public override async Task<BitmapSource> TakePhoto()
        {
            try
            {
                using (var stream = new MemoryStream(_bitmapDataBuff))
                {
                    var bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = stream;
                    bitmapImage.EndInit();
                    return await Task.FromResult(bitmapImage);
                }
            }
            catch (Exception ex)
            {

            }
            return null;
        }

        public override async Task<double> ImageRealWidth()
        {
            return await Task.FromResult(0.0);
        }
    }
}
