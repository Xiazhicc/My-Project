using ColposcopeManager.Configs;
using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.ViewModels.Cases
{
    public class VisitReportInfoViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        public BindObject<VisitResultModel> CurrentVisitResult { get; } = new VisitResultModel();
        public BindObject<CaseViewModel> CaseModel { get; } = new CaseViewModel();
        private string _HospitalName;
        /// <summary>
        /// 医院名称
        /// </summary>
        public string HospitalName
        {
            get => _HospitalName;
            set => SetProperty(ref _HospitalName, value);
        }
        private BitmapSource _VisitRCIImg1;
        public BitmapSource VisitRCIImg1
        {
            get => _VisitRCIImg1;
            set => SetProperty(ref _VisitRCIImg1, value);
        }
        private BitmapSource _VisitRCIImg2;
        public BitmapSource VisitRCIImg2
        {
            get => _VisitRCIImg2;
            set => SetProperty(ref _VisitRCIImg2, value);
        }
        public BindObject<string> ObserveAnalysis { get; } = "";
        public BindObject<string> Recommend { get; } = "";
        private string _currentReportType;
        /// <summary>
        /// 保存图片到本地路径
        /// </summary>
        public string CurrentReportType
        {
            get => _currentReportType;
            set => SetProperty(ref _currentReportType, value);
        }
        private List<VisitImagesViewModel> _selectVisitImg;
        /// <summary>
        /// 选择的病理图片集合
        /// </summary>
        public List<VisitImagesViewModel> SelectVisitImg
        {
            get => _selectVisitImg;
            set => SetProperty(ref _selectVisitImg, value);
        }
        private bool _isEdit;
        public bool isEdit
        {
            get => _isEdit;
            set => SetProperty(ref _isEdit, value);
        }
        public BindObject<bool> IsShowVisitList { get; } = false;
        private List<ToolBoxItem> _toolBoxItems;
        public List<ToolBoxItem> ToolBoxItems
        {
            get => _toolBoxItems;
            set => SetProperty(ref _toolBoxItems, value);
        }
        private List<ToolBoxItem> _toolBoxItems1;
        public List<ToolBoxItem> ToolBoxItems1
        {
            get => _toolBoxItems1;
            set => SetProperty(ref _toolBoxItems1, value);
        }
        private List<ToolBoxItem> _toolBoxItems2;
        public List<ToolBoxItem> ToolBoxItems2
        {
            get => _toolBoxItems2;
            set => SetProperty(ref _toolBoxItems2, value);
        }
        private string _RCI_BJF;
        public string RCI_BJF
        {
            get => _RCI_BJF;
            set => SetProperty(ref _RCI_BJF, value);
        }
        private string _RCI_YSF;
        public string RCI_YSF
        {
            get => _RCI_YSF;
            set => SetProperty(ref _RCI_YSF, value);
        }
        private string _RCI_XGF;
        public string RCI_XGF
        {
            get => _RCI_XGF;
            set => SetProperty(ref _RCI_XGF, value);
        }
        private string _RCI_DFYF;
        public string RCI_DFYF
        {
            get => _RCI_DFYF;
            set => SetProperty(ref _RCI_DFYF, value);
        }
        public BindObject<string> RCIScore { get; } = "";
        #endregion
        #region 定义方法
        public DelegateCommand CloseCommand { get; }
        public DelegateCommand<FrameworkElement> RegisterControlCommand { get; }
        public DelegateCommand PrintCommand { get; }
        #endregion
        private readonly ICaseService _caseService;
        private IRegionNavigationJournal _journal;
        public VisitReportInfoViewModel(ICaseService caseService, IEventAggregator eventAggregator, IUserSessionService userSession) : base(eventAggregator, userSession)
        {
            _caseService = caseService;
            CloseCommand = new DelegateCommand(BackView);
            PrintCommand = new DelegateCommand(PrintReport);
            ToolBoxItems = new List<ToolBoxItem>
            {
                    new ToolBoxItem("P0", "","P0=息肉", typeof(TextDrawTool)),
                    new ToolBoxItem("C", "","C =湿疣", typeof(TextDrawTool)),
                    new ToolBoxItem("L", "","L =粘膜白斑", typeof(TextDrawTool)),
                    new ToolBoxItem("PG", "","PG=着色病变", typeof(TextDrawTool)),
                    new ToolBoxItem("W", "","W =醋酸白上皮", typeof(TextDrawTool)),
                    new ToolBoxItem("P", "","P =点状血管", typeof(TextDrawTool)),
                    new ToolBoxItem("B", "","B =活检数量", typeof(TextDrawTool)),
                    new ToolBoxItem("V", "","V =非典型血管", typeof(TextDrawTool)),
                    new ToolBoxItem("E", "","E =糜烂区", typeof(TextDrawTool)),
                    new ToolBoxItem("I", "","I =浸润性癌", typeof(TextDrawTool)),
                    new ToolBoxItem("G0", "","G0=腺口", typeof(TextDrawTool)),
                    new ToolBoxItem("AT", "","AT=异常转化区", typeof(TextDrawTool)),
                    new ToolBoxItem("M", "","M =镶嵌", typeof(TextDrawTool)),
                    new ToolBoxItem("X", "","X =活检部位（点）", typeof(TextDrawTool)),
            };
            ToolBoxItems1 = ToolBoxItems.GetRange(0, 7);
            ToolBoxItems2 = ToolBoxItems.Skip(7).ToList();
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            _journal = navigationContext.NavigationService.Journal;
            HospitalName = AppConfig.HospitalName;
            if (navigationContext.Parameters.TryGetValue("parameter", out Parameter parameter))
            {
                CaseModel.Value = parameter._caseModel;
                CurrentVisitResult.Value = parameter._visitResultModel;
                InitData();
            }
            //进入页面时加载数据 
        }
        public void InitData()
        {
            CurrentPatient.Value = _caseService.GetPatient(CaseModel.Value.PatientNumber);
            var VisitImgItems = _caseService.GetVisitImages(CaseModel.Value.VisitNumber);
            if (VisitImgItems != null && VisitImgItems.Count > 0)
            {
                VisitImgItems.ForEach(c => { c.ImageUrl = AppConfig.ImageSavePath + c.ImageUrl; });
            }
            if (CurrentVisitResult.Value != null)
            {
                CurrentReportType = CurrentVisitResult.Value.ReportType;
                var rciUrls = CurrentVisitResult.Value.RCI_ImageUrl.Split(';');
                VisitRCIImg1 = UtilsCommon.ToBitmapImage(AppConfig.ImageSavePath + $"{rciUrls[0]}");
                VisitRCIImg2 = UtilsCommon.ToBitmapImage(AppConfig.ImageSavePath + $"{rciUrls[1]}");
                var imgIds = CurrentVisitResult.Value.ImageIds.Split(',');
                if (SelectVisitImg == null)
                    SelectVisitImg = new List<VisitImagesViewModel>();
                else
                    SelectVisitImg.Clear();
                foreach (var item in imgIds)
                {
                    var imgItem = VisitImgItems.Find(c => c.Id.ToString() == item);
                    imgItem.IsSelected = true;
                    SelectVisitImg.Add(imgItem);
                }
                if (CurrentVisitResult.Value.RCI_BJF != null)
                    RCI_BJF = CurrentVisitResult.Value.RCI_BJF.ToString();
                if (CurrentVisitResult.Value.RCI_YSF != null)
                    RCI_YSF = CurrentVisitResult.Value.RCI_YSF.ToString();
                if (CurrentVisitResult.Value.RCI_XGF != null)
                    RCI_XGF = CurrentVisitResult.Value.RCI_XGF.ToString();
                if (CurrentVisitResult.Value.RCI_DFYF != null)
                    RCI_DFYF = CurrentVisitResult.Value.RCI_DFYF.ToString();
                if (CurrentVisitResult.Value.RCI_TotalScore != null)
                    RCIScore.Value = CurrentVisitResult.Value.RCI_TotalScore.ToString();
                ObserveAnalysis.Value = CurrentVisitResult.Value.ObserveAnalysis;
                Recommend.Value = CurrentVisitResult.Value.Recommend;
            }
            else
            {
                Core.Dialogs.Dialog.Error("未查询检查报告");
                _journal.GoBack();
            }
        }
        private void BackView()
        {
            _journal.GoBack();
        }
        private void PrintReport()
        {
            AppConfig.Print_Diagnose_Template = PopupConfigs.Print_Diagnose_Templates[PopupConfigs.ReportTypes.FindIndex(c => c == CurrentVisitResult.Value.ReportType)];
            var printDiagnose = Utils.PrinterUtils.VisitResultToPrinterModel(CurrentVisitResult.Value, CaseModel.Value, SelectVisitImg);
            try
            {
                PrinterHelper.Print_DiagnoseReport(printDiagnose);
                if (!AppConfig.Print_IsShowPreview)
                {
                    Core.Dialogs.Dialog.Info("打印中，请稍后。");
                }
                NLogger.Instance.Info($"打印操作结束");
            }
            catch (Exception ex)
            {
                Core.Dialogs.Dialog.Error("打印失败。", $"打印失败:{ex}");
            }
        }
        public class Parameter
        {
            public bool _isEdit = true;
            public CaseViewModel _caseModel;
            public VisitResultModel _visitResultModel;
            public Parameter(CaseViewModel caseModel, VisitResultModel visitResultModel)
            {
                _caseModel = caseModel;
                _visitResultModel = visitResultModel;
            }
        }
    }
}
