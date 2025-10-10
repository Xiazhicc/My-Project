using ColposcopeManager.Camera.Interface;
using Prism.Ioc;

namespace ColposcopeManager.Camera
{
    internal class Startup : IPreRegisterTypes
    {
        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //string cameraModel = AppConfigHelper.GetAppConfig("Camera_Model");
            ////if (cameraModel == "M2")
            ////{
            //    containerRegistry.RegisterSingleton<ICameraProvider, DinoLiteCameraProvider>();
            ////}
            ////else
            ////{
            ////    containerRegistry.Register<ICameraProvider, WPFMediaKitCameraProvider>();
            ////}
        }
    }
}
