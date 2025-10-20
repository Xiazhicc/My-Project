using ColposcopeManager.Camera;
using ColposcopeManager.Camera.CamearProviders;
using ColposcopeManager.Camera.Commands;
using ColposcopeManager.Camera.Enums;
using ColposcopeManager.Camera.Models;
using ColposcopeManager.Camera.Services;
using ColposcopeManager.Camera.Util;
using ColposcopeManager.Configs;
using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.Event;
using ColposcopeManager.Events;
using ColposcopeManager.ViewModels.Cases;
using DirectShowLib;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using MessageBox = HandyControl.Controls.MessageBox;

namespace ColposcopeManager.ViewModels.Visits
{
    public class VisitIndexViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<CaseViewModel> CaseViewModel { get; set; } = new BindObject<CaseViewModel>();
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        private IRegionNavigationJournal _journal;
        private IVisitImagesService _visitImagesService;
        #region 串口摄像头相关
        private static SerialPortUtil serialPortUtil = new SerialPortUtil(AppConfig.PortName, AppConfig.BaudRate);
        IAMCameraControl cameraControl;
        IBaseFilter sourceFilter = null;
        //焦远焦近
        int currentFocus;
        int minFocus, maxFocus;
        //放大缩小
        int currentZoom;
        int minZoom, maxZoom;
        #endregion
        public enum CameraTypes
        {
            /// <summary>
            /// 手持
            /// </summary>
            DinoLite,
            /// <summary>
            /// 单反
            /// </summary>
            SLR
        }
        /// <summary>
        /// 使用 相机类型
        /// DinoLite
        /// SLR
        /// </summary>
        private CameraTypes CameraType = CameraTypes.DinoLite;

        //private FrameworkElement _CameraControl;
        /// <summary>
        /// 镜头显示内容
        /// </summary>
        private FrameworkElement _CameraControl;
        public FrameworkElement CameraControl
        {
            get => _CameraControl;
            private set => SetProperty(ref _CameraControl, value);
        }
        public event EventHandler<ImageItem> TakePhotoEventHandler;
        public event EventHandler<string> VideoRecordEventHandler;
        public ObservableCollection<CameraInfo> Cameras { get; set; }
        public BindObject<bool> IsOpenCamera { get; } = false;
        public BindObject<bool> IsRecordingVideo { get; } = false;

        public BindObject<bool> IsInCameraMode { get; } = false;

        public BindObject<bool> HasCamera { get; } = false;
        #endregion
        #region 定义方法
        public DelegateCommand CloseCommand => new DelegateCommand(BackView);
        public ICommand CloseAndSaveCommand => new AsyncDelegateCommand(CloseAndSave);
        #endregion

        private readonly IRegionManager _regionManager;
        private readonly ICaseService _caseService;
        private readonly IDialogService _dialogService;

        public VisitIndexViewModel(IDialogService dialogService, IRegionManager regionManager, IVisitImagesService visitImagesService, ICaseService caseService, IEventAggregator eventAggregator, IUserSessionService userSession) :
            base(eventAggregator, userSession)
        {
            _dialogService = dialogService;
            _caseService = caseService;
            _regionManager = regionManager;
            _visitImagesService = visitImagesService;
            try
            {
                ReloadCamera();
                _eventAggregator.GetEvent<PedalSwitchEvent>().Subscribe(PedalSwitchTakePhoto);
                HasCamera.Value = _cameraService.GetCameraCount() != 0;
            }
            catch (DllNotFoundException ex)
            {
                Core.Dialogs.Dialog.Error($"缺少相关库文件，{ex.Message}。");
            }
            catch (Exception ex)
            {
                Core.Dialogs.Dialog.Error(ex.Message);
            }
            Cameras = new ObservableCollection<CameraInfo>();
            GetCameraDevices();
            LEDLevel.Value = AppConfig.Carmera_LEDLevel;
        }
        private void BackView()
        {
            _journal.GoBack();
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            _journal = navigationContext.NavigationService.Journal;
            if (navigationContext.Parameters.TryGetValue("parameter", out Parameter parameter))
            {
                Images.Clear();
                CaseViewModel.Value = parameter.CaseViewModel;
                CurrentPatient.Value = _caseService.GetPatient(parameter.CaseViewModel.PatientNumber);
                var VisitImgItems = _caseService.GetVisitImages(CaseViewModel.Value.VisitNumber);
                if (VisitImgItems != null && VisitImgItems.Count > 0)
                {
                    foreach (var item in VisitImgItems)
                    {
                        ImageItem item1 = new ImageItem(item.ImageUrl);
                        Images.Add(item1);
                    }
                }
            }
            TakePhotoEventHandler += LiveVideoViewModel_TakePhotoEventHandler;
            VideoRecordEventHandler += LiveVideoViewModel_VideoRecordEventHandler;
        }
        private void LiveVideoViewModel_VideoRecordEventHandler(object sender, string e)
        {

            if (Images.Count >= 20)
            {
                MessageBox.Show($"导入视频和图片数量不能大于20个", "提示", icon: MessageBoxImage.Error);
                return;
            }
            Images.Add(new VideoItem(e));
        }
        public class Parameter
        {
            public CaseViewModel CaseViewModel { set; get; }

            public Parameter(CaseViewModel CaseViewModel)
            {
                this.CaseViewModel = CaseViewModel;
            }
        }

        private async Task CloseAndSave()
        {
            try
            {
                foreach (MediaItemBase item in Images)
                {
                    if (!item.IsSave)
                    {
                        string imgUrl = await item.Save(AppConfig.ImageSavePath);
                        VisitImagesModel visitImagesModel = new VisitImagesModel();
                        visitImagesModel.VisitNumber = CaseViewModel.Value.VisitNumber;
                        visitImagesModel.ImageUrl = imgUrl.Replace(AppConfig.ImageSavePath, "");
                        //visitImagesModel.Name = item.PathologyImage.ToString();
                        visitImagesModel.FileType = item.MediaType.ToString();
                        _visitImagesService.AddVisitImages(visitImagesModel);
                    }
                }
            }
            catch (Exception ex)
            {
                Core.Dialogs.Dialog.Error($"写入文件发生错误\n{ex.Message}", "错误", true);
                return;
            }
            _journal.GoBack();
            //跳转页面 加载模块
            var visitResult = _caseService.GetVisitResult(CaseViewModel.Value.VisitNumber);
            if (visitResult != null)
            {
                var parameter = new VisitReportInfoViewModel.Parameter(CaseViewModel.Value, visitResult);
                _regionManager.RequestNavigate(NavigateViewConfig.MainContext, NavigateViewConfig.VisitReportInfoView, new NavigationParameters() { { "parameter", parameter } });
            }
            else
            {
                var parameter = new EditVisitReportViewModel.Parameter(CaseViewModel.Value.VisitNumber);
                _regionManager.RequestNavigate(NavigateViewConfig.MainContext, NavigateViewConfig.EditVisitReportView, new NavigationParameters() { { "parameter", parameter } });
            }
        }

        //private IDialogService _dialogService => LazyServiceProvider.Instance.LazyGetService<IDialogService>();
        // private CameraService _cameraService => LazyServiceProvider.Instance.LazyGetService<CameraService>();
        private CameraService _cameraService = new CameraService();
        //internal Border LiveVideoBorder { get; set; }
        #region 大体镜调节
        private void CameraInit(string cameraName, string cameraId)
        {
            if (null != serialPortUtil)
            {
                serialPortUtil.CommandReceived -= CommPortResultHandler;
            }
            serialPortUtil.Dispose();
            serialPortUtil.Open();
            // 枚举视频输入设备
            DsDevice[] videoInputDevices = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);

            Console.WriteLine("可用摄像头:");
            DsDevice selectedDevice = null;

            for (int i = 0; i < videoInputDevices.Length; i++)
            {
                if (!string.IsNullOrEmpty(cameraName) && videoInputDevices[i].Name == cameraName)
                {
                    selectedDevice = videoInputDevices[i];
                    break;
                }
                else if (!string.IsNullOrEmpty(cameraId) && videoInputDevices[i].DevicePath.Contains(cameraId))
                {
                    selectedDevice = videoInputDevices[i];
                    break;
                }
            }

            if (videoInputDevices.Length > 0)
            {
                // 选择第一个摄像头
                // 创建FilterGraph
                IFilterGraph2 filterGraph = new FilterGraph() as IFilterGraph2;

                // 添加摄像头源
                filterGraph.AddSourceFilterForMoniker(
                    selectedDevice.Mon,
                    null,
                    selectedDevice.Name,
                    out sourceFilter);

                // 这里可以继续构建处理管道，如添加编码器、渲染器等
                // 获取摄像头控制接口
                cameraControl = sourceFilter as IAMCameraControl;
                // 获取焦距范围
                CameraControlFlags flags;
                int step, defaultValue;
                cameraControl.GetRange(CameraControlProperty.Focus,
                    out minFocus, out maxFocus,
                    out step, out defaultValue,
                    out flags);

                if (flags.HasFlag(CameraControlFlags.Auto))
                {
                    cameraControl.Set(CameraControlProperty.Focus, defaultValue, CameraControlFlags.Manual);
                    Console.WriteLine("已切换为手动对焦模式");
                }

                cameraControl.GetRange(CameraControlProperty.Zoom,
                    out minZoom, out maxZoom,
                    out step, out defaultValue,
                    out flags);

                currentZoom = defaultValue;
                Console.WriteLine($"已初始化摄像头: {selectedDevice.Name}");
            }
            else
            {
                Console.WriteLine("未找到摄像头设备");
            }

            serialPortUtil.CommandReceived += CommPortResultHandler;
        }

        private void CommPortResultHandler(string response)
        {
            if (!string.IsNullOrEmpty(response))
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    //焦远
                    if (response.Contains("30"))
                    {
                        AddFocus();
                    }
                    //焦近
                    if (response.Contains("31"))
                    {
                        DeleteFocus();
                    }
                    //放大
                    if (response.Contains("40"))
                    {
                        ZoomIn();
                    }
                    //缩小
                    if (response.Contains("41"))
                    {
                        ZoomOut();
                    }
                    //采集
                    if (response.Contains("50"))
                    {
                        TakePhoto();
                    }
                    //自动对焦
                    if (response.Contains("32"))
                    {
                        AutoFocus();
                    }
                    //冻结
                    if (response.Contains("60"))
                    {
                        CameraPause();
                    }
                    //白平衡
                    if (response.Contains("10"))
                    {
                        WhiteBalance();
                    }
                });
            }
        }

        /// <summary>
        /// 白平衡
        /// </summary>
        private void WhiteBalance()
        {
            IAMVideoProcAmp videoProcAmp = sourceFilter as IAMVideoProcAmp;
            if (videoProcAmp == null)
            {
                return;
            }
            VideoProcAmpFlags flags;
            int minValue, maxValue, stepSize, defaultValue, currentValue;

            // 检查白平衡是否可调
            int hr = videoProcAmp.GetRange(
                VideoProcAmpProperty.WhiteBalance,
                out minValue, out maxValue,
                out stepSize, out defaultValue,
                out flags);

            DsError.ThrowExceptionForHR(hr);

            bool canAutoWhiteBalance = flags.HasFlag(VideoProcAmpFlags.Auto);
            //  bool canManualAdjust = flags.HasFlag(VideoProcAmpFlags.Manual);
        }

        /// <summary>
        /// 冻结
        /// </summary>
        private void CameraPause()
        {
            SelectedCameraProvider.IsCameraPause = !SelectedCameraProvider.IsCameraPause;
        }
        /// <summary>
        /// 自动对焦
        /// </summary>
        private void AutoFocus()
        {
            cameraControl.Set(
               CameraControlProperty.Focus,
               0, // 值被忽略（自动模式）
               CameraControlFlags.Auto);

        }
        private void DeleteFocus()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                currentFocus -= 10;
                currentFocus = Math.Max(minFocus, Math.Min(maxFocus, currentFocus));
                cameraControl.Set(CameraControlProperty.Focus, currentFocus, CameraControlFlags.Manual);
            }));
        }
        private void AddFocus()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                currentFocus += 10;
                currentFocus = Math.Max(minFocus, Math.Min(maxFocus, currentFocus));
                cameraControl.Set(CameraControlProperty.Focus, currentFocus, CameraControlFlags.Manual);
            }));
        }
        private void ZoomOut()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                currentZoom -= 10;
                currentZoom = Math.Max(minZoom, Math.Min(maxZoom, currentZoom));
                cameraControl.Set(CameraControlProperty.Zoom, currentZoom, CameraControlFlags.Manual);
            }));
        }
        private void ZoomIn()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                currentZoom += 10;
                currentZoom = Math.Max(minZoom, Math.Min(maxZoom, currentZoom));
                cameraControl.Set(CameraControlProperty.Zoom, currentZoom, CameraControlFlags.Manual);
            }));
        }
        #endregion
        /// <summary>
        /// 手持相机
        /// </summary>
        private DinoLiteCameraProvider _dinoLiteCamera;
        private DinoLiteCameraSetting _dinoLiteCameraSetting
        {
            get
            {
                return new DinoLiteCameraSetting
                {
                    CameraName = AppConfig.Camera_Name,
                    UseTouch = AppConfig.Camera_UseTouch,
                    AutoExposure = AppConfig.Carmera_AutoExposure,
                    Led = (LedStatus)AppConfig.Carmera_LEDStaus,
                    LedLevel = AppConfig.Carmera_LEDLevel,
                    Resolution = new Camera.VideoResolution(AppConfig.Camera_Resolution)
                };
            }
            set
            {

            }
        }
        private DinoLiteCameraSetting _dinoLiteCameraSettingForId;
        /// <summary>
        /// 单反相机
        /// </summary>
        private DefaultCameraProvider _sLRCamera;

        private CameraSetting _sLRCameraSetting
        {
            get
            {
                return new CameraSetting
                {
                    CameraName = AppConfig.Camera_T_Name,
                    Resolution = new Camera.VideoResolution(AppConfig.Camera_T_Resolution)
                };
            }
        }
        /// <summary>
        /// 使用中的相机
        /// </summary>

        private ICameraProvider SelectedCameraProvider;
        public BindObject<int> LEDLevel { get; } = 0;


        public ICommand EditLEDLevelCommand => new AsyncDelegateCommand(EditLEDLevel);

        private async Task EditLEDLevel()
        {
            AppConfig.Carmera_LEDLevel = LEDLevel.Value;
            if (SelectedCameraProvider is DinoLiteCameraProvider dinoLiteCamera)
            {
                dinoLiteCamera.SetLEDLevel(LEDLevel.Value);
            }
        }
        private void ReloadCamera()
        {
            _dinoLiteCamera = new DinoLiteCameraProvider();
            _sLRCamera = new DefaultCameraProvider();

            SelectedCameraProvider = _dinoLiteCamera;
            _dinoLiteCamera.TouchPressed += _cameraService_TouchPressed;
            _dinoLiteCamera.DeviceLostEvent += CameraService_DeviceLost;

        }

        private async void PedalSwitchTakePhoto()
        {
            await TakePhoto();
        }

        /// <summary>
        /// 获取镜头列表
        /// </summary>
        private void GetCameraDevices()
        {
            Cameras.Clear();
            var list = _cameraService.GetCameras();
            foreach (var camera in list)
            {
                if (camera.DeviceId.Contains("pid_2cd1"))
                {
                    Cameras.Add(camera);
                    SwitchDinoCamera(camera.DeviceId);
                }
            }
        }

        private void CameraService_DeviceLost(object esender, EventArgs e)
        {
            //LiveVideoBorder.Child = null;
        }

        public ICommand RefreshCommand => new AsyncDelegateCommand(Refresh);


        public async Task Refresh()
        {
            if (SelectedCameraProvider != null)
            {
                await Task.Delay(1000);
                await SelectedCameraProvider.Refresh();
                HasCamera.Value = _cameraService.GetCameraCount() != 0;
                if (AppConfig.IsCameras)
                {
                    await _openCamera();
                }
                else
                {
                    await _openCamera(CameraType);
                }
            }
            else
            {
                MessageBox.Error("摄像头刷新失败", "错误");
            }
        }

        public ICommand SwitchCameraCommand => new AsyncDelegateCommand<string>(SwitchCamera);
        public ICommand SwitchDinoCameraCommand => new AsyncDelegateCommand<string>(SwitchDinoCamera);
        private async Task SwitchDinoCamera(string arg)
        {
            _dinoLiteCameraSettingForId = new DinoLiteCameraSetting
            {
                CameraName = AppConfig.Camera_Name,
                UseTouch = AppConfig.Camera_UseTouch,
                AutoExposure = AppConfig.Carmera_AutoExposure,
                Led = (LedStatus)AppConfig.Carmera_LEDStaus,
                LedLevel = AppConfig.Carmera_LEDLevel,
                Resolution = new Camera.VideoResolution(AppConfig.Camera_Resolution)
            };
            //根据id号获取设备对象
            CameraInfo cameraInfo = _cameraService.GetCameras(arg);
            //根据设备对象获取分辨率
            var videoResolution = _cameraService.GetCameraResolutions(cameraInfo).Where(v => v.Width <= AppConfig.ListCamerasWidth).OrderByDescending(v => v.Width).FirstOrDefault();
            NLogger.Instance.Debug($"videoResolution:{videoResolution.Width.ToString()}");
            //拼接开启参数
            if (videoResolution.Width != 0)
            {
                _dinoLiteCameraSettingForId.Resolution = videoResolution;
            }
            _videoResolution = videoResolution;
            _dinoLiteCameraSettingForId.DeviceId = cameraInfo.DeviceId;
        }
        /// <summary>
        /// 多镜头并列使用  开启镜头
        /// </summary>
        /// <returns></returns>
        public async Task<bool> _openCamera()
        {
            if (null == _dinoLiteCameraSettingForId)
            {
                MessageBox.Error("请插好摄像头", "错误");
                return false;
            }
            bool ret = false;

            ret = await _dinoLiteCamera.OpenWideAngleCameraForId(_dinoLiteCameraSettingForId);
            CameraInit(null, _dinoLiteCameraSettingForId.DeviceId);


            if (ret)
            {

                CameraControl = SelectedCameraProvider.CameraControl;

                IsInCameraMode.Value = true;
                IsOpenCamera.Value = true;
                _eventAggregator.GetEvent<CameraSwitchEvent>().Publish(true);
                return true;
            }
            else
            {
                MessageBox.Error("打开摄像头失败", "错误");
            }
            return false;
        }
        private async Task SwitchCamera(string arg)
        {
            bool tempIsOPen = IsOpenCamera.Value;

            await CloseCamera();
            if (arg == CameraTypes.DinoLite.ToString())
            {
                CameraType = CameraTypes.DinoLite;
                SelectedCameraProvider = _dinoLiteCamera;
            }
            else if (arg == CameraTypes.SLR.ToString())
            {
                CameraType = CameraTypes.SLR;
                SelectedCameraProvider = _sLRCamera;
            }
            if (tempIsOPen)
            {
                await Task.Delay(100);

                await _openCamera(CameraType);
            }
        }

        public ICommand OpenCameraCommand => new AsyncDelegateCommand(OpenCamera);
        public async Task<bool> OpenCamera()
        {
            ReloadCamera();
            //判断是否为多镜头模式
            if (AppConfig.IsCameras)
            {
                return await _openCamera();
            }
            else
            {
                return await _openCamera(CameraType);

            }
        }

        public async Task<bool> _openCamera(CameraTypes cameraType)
        {
            bool ret = false;

            if (SelectedCameraProvider is DinoLiteCameraProvider)
            {
                _videoResolution = _dinoLiteCameraSetting.Resolution;
                ret = await _dinoLiteCamera.OpenCamera(_dinoLiteCameraSetting);
            }
            else
            {
                //大体镜
                ret = await _sLRCamera.OpenCamera(_sLRCameraSetting);
                CameraInit(_sLRCameraSetting.CameraName, null);
            }

            if (ret)
            {

                CameraControl = SelectedCameraProvider.CameraControl;

                IsInCameraMode.Value = true;
                IsOpenCamera.Value = true;
                _eventAggregator.GetEvent<CameraSwitchEvent>().Publish(true);
                return true;
            }
            else
            {
                MessageBox.Error("打开摄像头失败", "错误");
            }
            return false;
        }

        public ICommand CloseCameraCommand => new AsyncDelegateCommand(CloseCamera);
        public async Task<bool> CloseCamera()
        {
            bool ret = false;
            ret = await SelectedCameraProvider.CloseCamera();
            if (ret)
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    CameraControl = null;
                });


                IsInCameraMode.Value = false;
                IsOpenCamera.Value = false;
                _eventAggregator.GetEvent<CameraSwitchEvent>().Publish(false);

                ReloadCamera();
                return true;
            }
            else
            {
                MessageBox.Error("关闭摄像头失败", "错误");
            }
            return false;
        }

        public ICommand TakePhotoCommand => new AsyncDelegateCommand(TakePhoto);

        private async void _cameraService_TouchPressed(object sender, object e)
        {
            await TakePhoto();
        }
        VideoResolution _videoResolution;
        /// <summary>
        /// 拍照
        /// </summary>
        /// <returns></returns>
        public async Task<BitmapSource> TakePhoto()
        {
            try
            {
                var bitmap = await SelectedCameraProvider.TakePhoto();
                double magnification = await SelectedCameraProvider.CameraMagnification();
                double realWidth = await SelectedCameraProvider.ImageRealWidth();

                ////获取当前分辨率和放大倍数
                //double videoWidth = _videoResolution.Width;
                //double videoHeight = _videoResolution.Height;
                //// double p = videoWidth / videoHeight = realWidth / realHeight
                //double realHeight = (videoHeight * realWidth) / videoWidth;
                ImageItem item = new ImageItem(bitmap, _videoResolution, 100);
                ////拍摄位置实际宽度
                //item.RealWidth = realWidth / 1000;
                ////拍摄位置实际高度
                //item.RealHeight = realHeight / 1000;

                //if (_dinoLiteCameraSettingForId.DeviceId.Contains(EnumHelper.GetDescription(typeof(CameraIdEnums), CameraIdEnums.Ordinary)))
                //{
                //    item.RealWidth = 6.8;
                //    item.RealHeight = 4.7;
                //}

                TakePhotoEventHandler?.Invoke(this, item);
                return bitmap;
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error(ex);
                MessageBox.Show("拍照出错，请检查设备后重试。", "错误", icon: MessageBoxImage.Error);
            }
            return null;
        }

        public ICommand RecordCommand => new AsyncDelegateCommand(VideoRecord);
        private string videoFilePath = "";
        public BindObject<bool> IsVideoRecordIsEnabled { get; } = false;
        private async Task VideoRecord()
        {
            IsRecordingVideo.Value = !IsRecordingVideo.Value;
            if (IsRecordingVideo.Value)
            {
                videoFilePath = MediaHelper.GetTempImagePath($"{Guid.NewGuid()}.mp4");
                if (!StartRecording(videoFilePath))
                {
                    IsRecordingVideo.Value = false;
                    MessageBox.Error("录制视频失败", "错误");
                }
            }
            else
            {
                await Task.Delay(3500);
                if (StopRecording())
                {
                    VideoRecordEventHandler?.Invoke(this, videoFilePath);
                }
                else
                {
                    IsRecordingVideo.Value = false;
                    MessageBox.Error("停止录制视频失败", "错误");
                }
            }
        }
        public bool StartRecording(string filePath)
        {
            return SelectedCameraProvider.StartVideoCapture(filePath);
        }

        public bool StopRecording()
        {
            return SelectedCameraProvider.StopVideoCapture();
        }

        public ObservableCollection<MediaItemBase> Images { get; } = new ObservableCollection<MediaItemBase>();
        private void LiveVideoViewModel_TakePhotoEventHandler(object sender, ImageItem e)
        {
            if (Images.Count >= 20)
            {
                MessageBox.Show($"导入视频和图片数量不能大于20个", "提示", icon: MessageBoxImage.Error);
                return;
            }
            if (e != null)
            {

                //SoundPlayer player = new SoundPlayer(Resource.ShutterSound);
                //player.Play();
                Images.Add(e);
            }
        }
        public ICommand RemoveImageCommand => new DelegateCommand<MediaItemBase>(RemoveImage);
        private void RemoveImage(MediaItemBase item)
        {
            if (MessageBox.Ask("是否要删除图片?", "警告") == MessageBoxResult.OK)
            {
                Images.Remove(item);
                MessageBox.Show("删除成功", "提示", icon: MessageBoxImage.Information);
            }
        }

        public ICommand EditImageCommand => new DelegateCommand<MediaItemBase>(EditImage);
        private void EditImage(MediaItemBase item)
        {
            //BitmapSource bitmapSource = UtilsCommon.ToBitmapImage(AppConfig.ImageSavePath + "20250926/5de565a0-1cca-44b0-94a6-47f5655325d9.png");
            BitmapSource bitmapSource = item.PreviewImage;
            var parameter = new EditVisitImageDialogViewModel.Parameter(bitmapSource);
            _dialogService.ShowDialog(NavigateViewConfig.EditVisitImageDialogView, new DialogParameters() { { "parameter", parameter } }, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    if (result.Parameters.TryGetValue("parameter", out BitmapSource bitmap))
                    {
                        Images.Remove(item);
                        ImageItem item1 = new ImageItem(bitmap, _videoResolution, 100);
                        Images.Add(item1);
                        //进入页面时加载数据 
                    }
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
    }
}
