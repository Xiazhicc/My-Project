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
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.Views.Cases;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.ViewModels.Cases
{
    public class EditVisitReportViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        public BindObject<VisitResultModel> CurrentVisitResult { get; } = new VisitResultModel();
        public BindObject<CaseViewModel> CaseModel { get; } = new CaseViewModel();
        /// <summary>
        /// 检查项目总数据集
        /// </summary>
        public BindObject<List<VisitDictionaryViewModel>> VisitDictionaryList { get; } = new List<VisitDictionaryViewModel>();
        /// <summary>
        /// 检查项目下拉菜单数据集
        /// </summary>
        public BindObject<List<VisitDictionaryViewModel>> TermDictionaryList { get; } = new List<VisitDictionaryViewModel>();
        public BindObject<List<VisitDictionaryViewModel>> MSCurrentSelectItems { get; } = new List<VisitDictionaryViewModel>();
        public BindObject<List<VisitDictionaryViewModel>> YJCurrentSelectItems { get; } = new List<VisitDictionaryViewModel>();
        public BindObject<bool> IsBackPreLevel { get; } = false;
        private VisitDictionaryViewModel _CurrentSelectModel;
        public VisitDictionaryViewModel CurrentSelectModel
        {
            get => _CurrentSelectModel;
            set => SetProperty(ref _CurrentSelectModel, value, UpdateVisitDictionary);
        }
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
            set => SetProperty(ref _currentReportType, value, UpdateReportType);
        }
        ///// <summary>
        ///// 检查项目数据集
        ///// </summary>
        //public BindObject<List<DictionaryModel>> DictionaryList { get; } = new List<DictionaryModel>();
        ///// <summary>
        ///// 选择的检查项目
        ///// </summary>
        //public BindObject<IList> SelectedInspectionItems { get; } = new List<DictionaryModel>();
        private List<VisitImagesViewModel> _visitImgItems;
        /// <summary>
        /// 患者病理图片集合
        /// </summary>
        public List<VisitImagesViewModel> VisitImgItems
        {
            get => _visitImgItems;
            set => SetProperty(ref _visitImgItems, value);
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
        public BindObject<string> IDType { get; }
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
        public BindObject<ToolBoxItem> SelectedDrawTool { get; } = new BindObject<ToolBoxItem>();
        public EditVisitReportView ReportView { get; private set; }
        private string _RCI_BJF;
        public string RCI_BJF
        {
            get => _RCI_BJF;
            set => SetProperty(ref _RCI_BJF, value, UpdateScore);
        }
        private string _RCI_YSF;
        public string RCI_YSF
        {
            get => _RCI_YSF;
            set => SetProperty(ref _RCI_YSF, value, UpdateScore);
        }
        private string _RCI_XGF;
        public string RCI_XGF
        {
            get => _RCI_XGF;
            set => SetProperty(ref _RCI_XGF, value, UpdateScore);
        }
        private string _RCI_DFYF;
        public string RCI_DFYF
        {
            get => _RCI_DFYF;
            set => SetProperty(ref _RCI_DFYF, value, UpdateScore);
        }
        public BindObject<string> RCIScore { get; } = "";
        public Dictionary<string, FrameworkElement> RegisteredControls { get; } = new Dictionary<string, FrameworkElement>();
        public BindObject<bool> IsSave { get; } = false;
        #endregion
        #region 定义方法
        public DelegateCommand CloseCommand => new DelegateCommand(BackView);
        public ICommand SelectImageCommand { get; }
        public ICommand ShowVisitImgListCommand { get; }
        public ICommand SelectVisitItemCommand { get; }
        public ICommand SelectDrawToolCommand { get; }
        public DelegateCommand<FrameworkElement> RegisterControlCommand { get; }
        public DelegateCommand SaveControlCommand { get; }
        public DelegateCommand PrintReportCommand { get; }
        public DelegateCommand ReturnPreLevelCommand { get; }
        public DelegateCommand<string> ClearCommand { get; }
        #endregion
        private readonly ICaseService _caseService;
        private readonly IDictionaryService _dictionaryService;
        private IRegionNavigationJournal _journal;
        public EditVisitReportViewModel(IDictionaryService dictionaryService, ICaseService caseService, IEventAggregator eventAggregator, IUserSessionService userSession) : base(eventAggregator, userSession)
        {
            _caseService = caseService;
            _dictionaryService = dictionaryService;
            SelectDrawToolCommand = new DelegateCommand<ToolBoxItem>(SelectDrawTool);
            SelectImageCommand = new DelegateCommand<VisitImagesViewModel>(SelectImage);
            ShowVisitImgListCommand = new DelegateCommand(ShowVisitImgList);
            SelectVisitItemCommand = new DelegateCommand<VisitDictionaryViewModel>(SelectVisitItem);
            RegisterControlCommand = new DelegateCommand<FrameworkElement>(ExecuteRegisterControlCommand);
            SaveControlCommand = new DelegateCommand(ExecuteSaveControlCommand);
            PrintReportCommand = new DelegateCommand(PrintReport);
            ReturnPreLevelCommand = new DelegateCommand(ReturnPreLevel);
            ClearCommand = new DelegateCommand<string>(ClearSelectVisit);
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
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            _journal = navigationContext.NavigationService.Journal;
            HospitalName = AppConfig.HospitalName;
            new Thread(new ThreadStart(GetDictionary)).Start();
            if (navigationContext.Parameters.TryGetValue("parameter", out Parameter parameter))
            {
                CaseModel.Value = _caseService.GetCaseModel(parameter._visitNumber);
                InitData();
            }
            //进入页面时加载数据 
        }
        public override void Loaded(UserControl content)
        {
            if (content is EditVisitReportView view)
            {
                ReportView = view;
            }
        }
        private void GetDictionary()
        {
            VisitDictionaryList.Value = _dictionaryService.GetVisitDictionary();
            if (VisitDictionaryList.Value != null)
            {
                TermDictionaryList.Value = VisitDictionaryList.Value.FindAll(c => c.ParentId == 0).ToList();
            }
        }
        private List<VisitDictionaryViewModel> InitDictionaryData(string type)
        {
            var list = VisitDictionaryList.Value.FindAll(c => c.ParentId == 0 && c.Type == type);
            if (list != null && list.Count > 0)
            {
                list.ForEach(c => c.Items = VisitDictionaryList.Value.FindAll(c1 => c1.ParentId == c.Id));
            }
            return list;
        }
        public List<VisitDictionaryViewModel> GetChildrenDictionarys(List<VisitDictionaryViewModel> parentData)
        {
            List<VisitDictionaryViewModel> list = null;
            if (parentData != null)
            {
                list = new List<VisitDictionaryViewModel>();
                foreach (var item in parentData)
                {
                    var menuItems = VisitDictionaryList.Value.FindAll(c => c.ParentId == item.Id);
                    item.Items = menuItems.Count > 0 ? GetChildrenDictionarys(menuItems) : null;
                    if (item.Items != null)
                        list.Add(item);
                }
            }
            return list;
        }
        public void InitData()
        {
            ToolBoxItems1 = ToolBoxItems.GetRange(0, 7);
            ToolBoxItems2 = ToolBoxItems.Skip(7).ToList();
            VisitImgItems = _caseService.GetVisitImages(CaseModel.Value.VisitNumber);
            if (VisitImgItems != null && VisitImgItems.Count > 0)
            {
                VisitImgItems.ForEach(c => { c.ImageUrl = AppConfig.ImageSavePath + c.ImageUrl; });
            }
            CurrentVisitResult.Value = new VisitResultModel();
            CurrentReportType = "四幅";
        }
        private void BackView()
        {
            _journal.GoBack();
        }
        int count = 1;
        private void ExecuteRegisterControlCommand(FrameworkElement element)
        {
            if (element == null || !element.IsVisible) return;
            string controlName = element.Name;
            if (string.IsNullOrEmpty(controlName))
                controlName = $"Control_{RegisteredControls.Count + 1}";
            if (!RegisteredControls.ContainsKey(controlName))
            {
                RegisteredControls[controlName] = element;
                NLogger.Instance.Error($"已注册控件: {controlName}");
            }
        }
        private void ExecuteSaveControlCommand()
        {
            CurrentVisitResult.Value.ObserveAnalysis = ObserveAnalysis.Value;
            CurrentVisitResult.Value.Recommend = Recommend.Value;
            CurrentVisitResult.Value.ReportType = CurrentReportType;
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.ReportType))
            {
                Core.Dialogs.Dialog.Error("请选择报告模板"); return;
            }
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.InspectionBodyPart))
            {
                Core.Dialogs.Dialog.Error("请选择检查部位"); return;
            }
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.PatientNarration))
            {
                Core.Dialogs.Dialog.Error("请填写患者主述"); return;
            }
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.Diagnosis))
            {
                Core.Dialogs.Dialog.Error("请填写拟诊结果"); return;
            }
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.ObserveAnalysis))
            {
                Core.Dialogs.Dialog.Error("请填写观察结果"); return;
            }
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.Recommend))
            {
                Core.Dialogs.Dialog.Error("请填写诊断意见"); return;
            }
            if (SelectVisitImg == null || SelectVisitImg.Count <= 0)
            {
                Core.Dialogs.Dialog.Error("请选择患者病理图片"); return;
            }
            if (ReportView != null)
            {
                if (ReportView.VisitReportIndex.VisitReport1.IsVisible)
                {
                    RegisteredControls[$"{CaseModel.Value.VisitNumber}_RCI1"] = ReportView.VisitReportIndex.VisitReport1.DrawView1;
                    RegisteredControls[$"{CaseModel.Value.VisitNumber}_RCI2"] = ReportView.VisitReportIndex.VisitReport1.DrawView2;
                }
                else if (ReportView.VisitReportIndex.VisitReport2.IsVisible)
                {
                    RegisteredControls[$"{CaseModel.Value.VisitNumber}_RCI1"] = ReportView.VisitReportIndex.VisitReport2.DrawView1;
                    RegisteredControls[$"{CaseModel.Value.VisitNumber}_RCI2"] = ReportView.VisitReportIndex.VisitReport2.DrawView2;
                }
                else if (ReportView.VisitReportIndex.VisitReport3.IsVisible)
                {
                    RegisteredControls[$"{CaseModel.Value.VisitNumber}_RCI1"] = ReportView.VisitReportIndex.VisitReport3.DrawView1;
                    RegisteredControls[$"{CaseModel.Value.VisitNumber}_RCI2"] = ReportView.VisitReportIndex.VisitReport3.DrawView2;
                }
                var paths = UtilsCommon.SaveMultipleControlsToImages(RegisteredControls, AppConfig.ImageSavePath + $"{DateTime.Now.ToString("yyyyMM")}/");
                if (paths != null && paths.Count > 0)
                {
                    CurrentVisitResult.Value.RCI_ImageUrl = string.Join(";", paths).Replace(AppConfig.ImageSavePath, "");
                }
            }
            CurrentVisitResult.Value.VisitNumber = CaseModel.Value.VisitNumber;
            CurrentVisitResult.Value.ImageIds = string.Join(",", SelectVisitImg.Select(c => c.Id));
            if (_caseService.AddVisitResult(CurrentVisitResult.Value) != null)
            {
                IsSave.Value = true;
                Core.Dialogs.Dialog.Info("保存成功", $"{CurrentVisitResult.Value.VisitNumber}检查报告数据添加成功");
            }
        }
        private void SelectImage(VisitImagesViewModel model)
        {
            if (model != null)
            {
                if (SelectVisitImg == null)
                    SelectVisitImg = new List<VisitImagesViewModel>();
                model.IsSelected = !model.IsSelected;
                if (model.IsSelected && SelectVisitImg.Count >= count)
                {
                    SelectVisitImg.First().IsSelected = false;
                }
                SelectVisitImg = VisitImgItems.FindAll(c => c.IsSelected).ToList();
                //if (!model.IsSelected || (model.IsSelected && SelectVisitImg.Count < count))
                //{
                //    SelectVisitImg = VisitImgItems.FindAll(c => c.IsSelected).ToList();
                //}
                //else
                //{
                //    SelectVisitImg.First().IsSelected = false;
                //    //Core.Dialogs.Dialog.Error($"报告图像最多可选择{count}张");
                //}
            }
        }
        private void UpdateVisitDictionary()
        {
            if (CurrentSelectModel != null)
            {
                MSCurrentSelectItems.Value = VisitDictionaryList.Value.FindAll(c => c.Type == "1" && c.ParentId == CurrentSelectModel.Id).ToList();
                YJCurrentSelectItems.Value = VisitDictionaryList.Value.FindAll(c => c.Type == "2" && c.ParentId == CurrentSelectModel.Id).ToList();
                IsBackPreLevel.Value = false;
            }
        }
        private void ReturnPreLevel()
        {
            var item = VisitDictionaryList.Value.Find(c => c.Id == MSCurrentSelectItems.Value.First().ParentId);
            MSCurrentSelectItems.Value = VisitDictionaryList.Value.FindAll(c => c.Type == "1" && c.ParentId == item.ParentId).ToList();
            YJCurrentSelectItems.Value = VisitDictionaryList.Value.FindAll(c => c.Type == "2" && c.ParentId == item.ParentId).ToList();
            if (item.ParentId == CurrentSelectModel.Id)
            {
                IsBackPreLevel.Value = false;
            }
        }
        private void SelectVisitItem(VisitDictionaryViewModel model)
        {
            if (model != null)
            {
                if (model.Type == "1")
                {
                    var temp = VisitDictionaryList.Value.FindAll(c => c.Type == "1" && c.ParentId == model.Id).ToList();
                    if (temp != null && temp.Count > 0)
                    {
                        MSCurrentSelectItems.Value = temp;
                        YJCurrentSelectItems.Value = VisitDictionaryList.Value.FindAll(c => c.Type == "2" && c.ParentId == model.Id).ToList();
                        IsBackPreLevel.Value = true;
                    }
                    else
                    {
                        model.IsSelected = !model.IsSelected;
                        if (model.IsSelected)
                        {
                            var str1 = string.IsNullOrWhiteSpace(ObserveAnalysis.Value) ? model.DictionaryContent : $"{Environment.NewLine + model.DictionaryContent}";
                            var str = ObserveAnalysis.Value + str1;
                            if (str.Length <= 500)
                                ObserveAnalysis.Value = str;
                            else
                                Core.Dialogs.Dialog.Info($"字数不能超过500");
                        }
                        else
                        {
                            ObserveAnalysis.Value = string.IsNullOrWhiteSpace(ObserveAnalysis.Value) ? "" : ObserveAnalysis.Value.Replace($"{Environment.NewLine + model.DictionaryContent}", "").Replace($"{model.DictionaryContent + Environment.NewLine}", "").Replace($"{model.DictionaryContent}", "");
                        }
                    }
                }
                else
                {
                    model.IsSelected = !model.IsSelected;
                    if (model.IsSelected)
                    {
                        var str1 = string.IsNullOrWhiteSpace(Recommend.Value) ? model.DictionaryContent : $"{Environment.NewLine + model.DictionaryContent}";
                        var str = Recommend.Value + str1;
                        if (str.Length <= 150)
                            Recommend.Value = str;
                        else
                            Core.Dialogs.Dialog.Info($"字数不能超过150");
                    }
                    else
                        Recommend.Value = string.IsNullOrWhiteSpace(Recommend.Value) ? "" : Recommend.Value.Replace($"{Environment.NewLine + model.DictionaryContent}", "").Replace($"{model.DictionaryContent + Environment.NewLine}", "").Replace($"{model.DictionaryContent}", "");
                }
            }
        }
        private void ClearSelectVisit(string type)
        {
            if (type == "1")
                ObserveAnalysis.Value = null;
            else if (type == "2")
                Recommend.Value = null;
        }
        private void ShowVisitImgList()
        {
            IsShowVisitList.Value = !IsShowVisitList.Value;
        }
        private void SelectDrawTool(ToolBoxItem drawTool)
        {
            ToolBoxItems.ForEach(a => a.IsSelected = false);
            SelectedDrawTool.Value = drawTool;
            SelectedDrawTool.Value.IsSelected = true;
        }
        private void UpdateReportType()
        {
            if (SelectVisitImg != null)
            {
                SelectVisitImg.Clear();
                SelectVisitImg = new List<VisitImagesViewModel>();
            }
            if (VisitImgItems != null && VisitImgItems.Count > 0)
            {
                VisitImgItems.ForEach(item => item.IsSelected = false);
            }
            switch (CurrentReportType)
            {
                case "单幅":
                    count = 1;
                    VisitRCIImg1 = Application.Current.FindResource("cydj-bw1") as BitmapImage;
                    VisitRCIImg2 = Application.Current.FindResource("cydj-bw1") as BitmapImage;
                    break;
                case "双幅":
                    count = 2;
                    VisitRCIImg1 = Application.Current.FindResource("cydj-bw2") as BitmapImage;
                    VisitRCIImg2 = Application.Current.FindResource("cydj-bw3") as BitmapImage;
                    break;
                case "四幅":
                    count = 4;
                    VisitRCIImg1 = Application.Current.FindResource("cydj-bw2") as BitmapImage;
                    VisitRCIImg2 = Application.Current.FindResource("cydj-bw3") as BitmapImage;
                    break;
            }
            CurrentVisitResult.Value.ReportType = CurrentReportType;
            RCI_BJF = null;
            RCI_YSF = null;
            RCI_XGF = null;
            RCI_DFYF = null;
            RCIScore.Value = null;
        }
        private void UpdateScore()
        {
            if (string.IsNullOrWhiteSpace(RCI_BJF) && string.IsNullOrWhiteSpace(RCI_YSF) && string.IsNullOrWhiteSpace(RCI_XGF) && string.IsNullOrWhiteSpace(RCI_DFYF))
            {
                CurrentVisitResult.Value.RCI_TotalScore = null;
                RCIScore.Value = null;
                return;
            }
            int total = 0;
            if (!string.IsNullOrWhiteSpace(RCI_BJF))
            {
                CurrentVisitResult.Value.RCI_BJF = int.Parse(RCI_BJF);
                total += (int)CurrentVisitResult.Value.RCI_BJF;
            }
            if (!string.IsNullOrWhiteSpace(RCI_YSF))
            {
                CurrentVisitResult.Value.RCI_YSF = int.Parse(RCI_YSF);
                total += (int)CurrentVisitResult.Value.RCI_YSF;
            }
            if (!string.IsNullOrWhiteSpace(RCI_XGF))
            {
                CurrentVisitResult.Value.RCI_XGF = int.Parse(RCI_XGF);
                total += (int)CurrentVisitResult.Value.RCI_XGF;
            }
            if (!string.IsNullOrWhiteSpace(RCI_DFYF))
            {
                CurrentVisitResult.Value.RCI_DFYF = int.Parse(RCI_DFYF);
                total += (int)CurrentVisitResult.Value.RCI_DFYF;
            }
            CurrentVisitResult.Value.RCI_TotalScore = total;
            RCIScore.Value = CurrentVisitResult.Value.RCI_TotalScore.ToString();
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
            public string _visitNumber;
            public Parameter(string visitNumber)
            {
                _visitNumber = visitNumber;
            }
        }
    }
}
