using ColposcopeManager.Configs;
using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.CustomerControl;
using ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.Views.Cases;
using DryIoc;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace ColposcopeManager.ViewModels.Cases
{
    public class CaseReportViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        public BindObject<CaseViewModel> CurrentCase { get; } = new CaseViewModel();
        public BindObject<BitmapSource> CurrentImage { get; } = new BindObject<BitmapSource>();
        private List<VisitImagesViewModel> _visitImgItems;
        public List<VisitImagesViewModel> VisitImgItems
        {
            get => _visitImgItems;
            set => SetProperty(ref _visitImgItems, value);
        }
        private List<ToolBoxItem> _toolBoxItems;
        public List<ToolBoxItem> ToolBoxItems
        {
            get => _toolBoxItems;
            set => SetProperty(ref _toolBoxItems, value);
        }
        public BindObject<string> ToolType { get; set; } = "";
        public BindObject<SolidColorBrush> Brush { get; set; } = Brushes.Red;
        public BindObject<int> FontSize { get; set; } = 12;
        public BindObject<UInt32> StrokeThickness { get; set; } = 2;
        public BindObject<ToolBoxItem> SelectedDrawTool { get; } = new BindObject<ToolBoxItem>();
        public DrawingCanvas DrawCanvas { get; private set; }
        #endregion
        #region 定义方法
        public DelegateCommand CloseCommand => new DelegateCommand(BackView);
        public ICommand SelectDrawToolCommand { get; }
        public ICommand SelectImageCommand { get; }
        public ICommand SelectToolCommand { get; }
        public ICommand EditImageCommand { get; }
        public ICommand DeleteImageCommand { get; }
        public ICommand SaveImageCommand { get; }
        #endregion
        private readonly ICaseService _caseService;
        private readonly IRegionManager _regionManager;
        private readonly IDialogService _dialogService;
        private IRegionNavigationJournal _journal;
        public CaseReportViewModel(IUserSessionService userSession, IDialogService dialogService, ICaseService caseService, IEventAggregator eventAggregator, IRegionManager regionManager)
            : base(eventAggregator, userSession)
        {
            _regionManager = regionManager;
            _caseService = caseService;
            _dialogService = dialogService;
            SelectDrawToolCommand = new DelegateCommand<ToolBoxItem>(SelectDrawTool);
            SelectImageCommand = new DelegateCommand<VisitImagesModel>(SelectImage);
            DeleteImageCommand = new DelegateCommand<VisitImagesModel>(DeleteImage);
            EditImageCommand = new DelegateCommand<string>(EditImage);
            SelectToolCommand = new DelegateCommand<string>(SelectTool);
            SaveImageCommand = new DelegateCommand(SaveImage);
            ToolBoxItems = new List<ToolBoxItem>
            {
                 new ToolBoxItem("指针", "", typeof(PointerDrawTool)),
                 new ToolBoxItem("画笔", "", typeof(PenDrawTool)),
                 new ToolBoxItem("直尺", null, typeof(RangingDrawTool)),
                 new ToolBoxItem("直线", "", typeof(LineDrawTool)),
                 new ToolBoxItem("箭头", "", typeof(ArrowDrawTool)),
                 new ToolBoxItem("矩形", "", typeof(RectangleDrawTool)),
                 new ToolBoxItem("椭圆", "", typeof(EllipseDrawTool)),
                 new ToolBoxItem("1", "","1", typeof(TextDrawTool)),
                 new ToolBoxItem("2", "","2", typeof(TextDrawTool)),
                 new ToolBoxItem("3", "","3", typeof(TextDrawTool)),
                 new ToolBoxItem("4", "","4", typeof(TextDrawTool)),
                 new ToolBoxItem("X1", "","X1", typeof(TextDrawTool)),
                 new ToolBoxItem("文本", "", typeof(TextDrawTool)),
                 new ToolBoxItem("橡皮擦", "", typeof(EraseDrawTool)),
            };
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            _journal = navigationContext.NavigationService.Journal;
            if (navigationContext.Parameters.TryGetValue("parameter", out Parameter parameter))
            {
                CurrentCase.Value = parameter._caseModel;
                VisitImgItems = _caseService.GetVisitImages(parameter._caseModel.VisitNumber);
                CurrentPatient.Value = _caseService.GetPatient(parameter._caseModel.PatientNumber);
                if (VisitImgItems != null && VisitImgItems.Count > 0)
                {
                    VisitImgItems.ForEach(c => { c.ImageUrl = UtilsCommon.BasePath + c.ImageUrl; });
                    CurrentImage.Value = UtilsCommon.ToBitmapImage(VisitImgItems.First().ImageUrl);
                }
                //进入页面时加载数据 
                InitData();
            }
        }
        public override void Loaded(UserControl content)
        {
            if (content is CaseReportView view)
            {
                DrawCanvas = view.DrawCanvas;
            }
        }
        public void InitData()
        {
            if (DrawCanvas != null)
            {
                DrawCanvas.Clear();
            }
            ToolType.Value = null;
            //SelectedDrawTool.Value = ToolBoxItems.First();
            //SelectedDrawTool.Value.IsSelected = true;
        }
        private void BackView()
        {
            _journal.GoBack();
        }
        private void SaveImage()
        {

        }
        private void SelectDrawTool(ToolBoxItem drawTool)
        {
            ToolBoxItems.ForEach(a => a.IsSelected = false);
            SelectedDrawTool.Value = drawTool;
            SelectedDrawTool.Value.IsSelected = true;
        }
        private void SelectImage(VisitImagesModel model)
        {
            if (DrawCanvas != null)
            {
                DrawCanvas.Clear();
            }
            if (model != null)
            {
                CurrentImage.Value = UtilsCommon.ToBitmapImage(model.ImageUrl);
            }
        }
        private void DeleteImage(VisitImagesModel model)
        {
            if (Core.Dialogs.Dialog.Confirm($"确定要删除?"))
            {
                model.State = 0;
                _caseService.DeleteVisitImage(model);
            }
        }
        private void EditImage(string type)
        {
            switch (type)
            {
                case "1":
                    CurrentImage.Value = ImageHelper.RotateImage(CurrentImage, 90);
                    break;
                case "2":
                    CurrentImage.Value = ImageHelper.InvertImage(CurrentImage);
                    break;
                case "3":
                    CurrentImage.Value = ImageHelper.MirrorImage(CurrentImage);
                    break;
            }
        }
        private void SelectTool(string toolType)
        {
            if (toolType == "检查记录")
            {
                var parameter = new EditVisitReportViewModel.Parameter(CurrentCase.Value.VisitNumber);
                _regionManager.RequestNavigate(NavigateViewConfig.MainContext, NavigateViewConfig.EditVisitReportView, new NavigationParameters() { { "parameter", parameter } });
                //_dialogService.ShowDialog(NavigateViewConfig.EditVisitReportDialogView, new DialogParameters() { { "parameter", parameter } }, result =>
                //{
                //    if (result.Result == ButtonResult.OK)
                //    {
                //    }
                //}, NavigateViewConfig.DialogViewModelBase);
            }
            else if (toolType == "打印报告")
            {
                //var visitResultModel = _caseService.GetVisitResult(CurrentCase.Value.VisitNumber);
                //if (visitResultModel == null)
                //{
                //    Core.Dialogs.Dialog.Info("请先填写检查报告");
                //    return;
                //}
                //var printDiagnose = new PrintDiagnoseModel()
                //{
                //    Patient_Code = CurrentCase.Value.CaseNumber,
                //    Patient_Name = CurrentCase.Value.PatientName,
                //    Patient_Age = CurrentCase.Value.Age,
                //    Doctor = CurrentCase.Value.DoctorName,
                //    Department = "妇产科",
                //    InspectionDate = DateTime.Parse(CurrentCase.Value.VisitDate),
                //};
                //if (visitResultModel != null && VisitImgItems != null && VisitImgItems.Count > 0 && !string.IsNullOrWhiteSpace(visitResultModel.ImageIds))
                //{
                //    printDiagnose.Diagnosis = visitResultModel.Diagnosis;
                //    printDiagnose.PI_Analysis = visitResultModel.ObserveAnalysis;
                //    printDiagnose.PI_Diagnosis = visitResultModel.ImageDiagnosis;
                //    printDiagnose.PI_Suggestion = visitResultModel.Recommend;
                //    var imgs = visitResultModel.ImageIds.Split(',');
                //    for (int i = 0; i < imgs.Length; i++)
                //    {
                //        var item = imgs[i];
                //        if (i == 0)
                //        {
                //            printDiagnose.Image1 = UtilsCommon.ConvertBitmapImageToBytes(VisitImgItems.Find(c => c.Id.ToString() == item).ImageUrl);
                //            printDiagnose.Image1_Name = item;
                //        }
                //        if (i == 1)
                //        {
                //            printDiagnose.Image2 = UtilsCommon.ConvertBitmapImageToBytes(VisitImgItems.Find(c => c.Id.ToString() == item).ImageUrl);
                //            printDiagnose.Image2_Name = item;
                //        }
                //        if (i == 2)
                //        {
                //            printDiagnose.Image3 = UtilsCommon.ConvertBitmapImageToBytes(VisitImgItems.Find(c => c.Id.ToString() == item).ImageUrl);
                //            printDiagnose.Image3_Name = item;
                //        }
                //        if (i == 3)
                //        {
                //            printDiagnose.Image4 = UtilsCommon.ConvertBitmapImageToBytes(VisitImgItems.Find(c => c.Id.ToString() == item).ImageUrl);
                //            printDiagnose.Image4_Name = item;
                //        }
                //    }
                //}
                //try
                //{
                //    PrinterHelper.Print_DiagnoseReport(printDiagnose);
                //    if (!AppConfig.Print_IsShowPreview)
                //    {
                //        Core.Dialogs.Dialog.Info("打印中，请稍后。");
                //    }
                //    NLogger.Instance.Info($"打印操作结束");
                //}
                //catch (Exception ex)
                //{
                //    Core.Dialogs.Dialog.Error("打印失败。", $"打印失败:{ex}");
                //}
            }
            else
                ToolType.Value = toolType;
        }
        public class Parameter
        {
            public CaseViewModel _caseModel;
            public Parameter(CaseViewModel caseModel)
            {
                _caseModel = caseModel;
            }
        }
    }
}
