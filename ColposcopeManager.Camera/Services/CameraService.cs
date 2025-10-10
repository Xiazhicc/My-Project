using ColposcopeManager.Camera.Models;
using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using FlashCap;
using System.Collections.Generic;
using System.Linq;

namespace ColposcopeManager.Camera.Services
{
    public class CameraService : ISingletonDependency
    {
        private List<CaptureDeviceDescriptor> _deviceList = new List<CaptureDeviceDescriptor>();

        public CameraService()
        {
            GetDevices();
        }

        public void GetDevices()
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
        public int GetCameraCount()
        {
            return _deviceList.Count;
        }
        public List<CameraInfo> GetCameras()
        {
            return _deviceList.Select(a => new CameraInfo { Name = a.Name, DeviceId = a.Identity.ToString() }).ToList();
        }
        public CameraInfo GetCameras(string deviceId)
        {
            var device = _deviceList.Where(a => a.Identity.ToString() == deviceId).FirstOrDefault();
            return new CameraInfo { Name = device.Name, DeviceId = device.Identity.ToString() };
        }
        /// <summary>
        /// 获取分辨率
        /// </summary>
        /// <param name="camera"></param>
        /// <returns></returns>
        public List<VideoResolution> GetCameraResolutions(CameraInfo camera)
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
                            NLogger.Instance.Debug($"all:{item.Width.ToString()}");
                            resolutions.Add(item);
                        }
                    }
                }
            }
            return resolutions;
        }

        public void Refresh()
        {
            GetDevices();
        }
    }
}
