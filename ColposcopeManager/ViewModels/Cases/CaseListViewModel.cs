using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.Event;
using Google.Protobuf.WellKnownTypes;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static ImTools.ImMap;

namespace ColposcopeManager.ViewModels.Cases
{
    public class CaseListViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<SearchTypes> SearchKeyModel { get; } = new SearchTypes();
        public BindObject<List<DictionaryModel>> DictionaryList { get; } = new List<DictionaryModel>();
        public BindObject<DictionaryModel> CurrentType { get; } = new DictionaryModel();
        private List<CaseViewModel> _caseList;
        public List<CaseViewModel> CaseList
        {
            get => _caseList;
            set => SetProperty(ref _caseList, value);
        }
        private string _startDate;
        public DateTime? StartDate
        {
            get => DateTime.TryParse(_startDate, out var date) ? date : (DateTime?)null;
            set => SetProperty(ref _startDate, value?.ToString("yyyy/MM/dd"));
        }
        private string _endDate;
        public DateTime? EndDate
        {
            get => DateTime.TryParse(_endDate, out var date) ? date : (DateTime?)null;
            set => SetProperty(ref _endDate, value?.ToString("yyyy/MM/dd"));
        }
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private int PageSize = 32;
        #endregion
        #region 定义方法
        public ICommand EditCaseCommand => new DelegateCommand<CaseViewModel>(EditCase);
        public ICommand DeleteCaseCommand => new DelegateCommand<CaseViewModel>(DeleteCase);
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        public ICommand SelectedCaseCommand => new DelegateCommand<CaseViewModel>(SelectedCase);
        public ICommand SelectedDateCommand => new DelegateCommand<string>(SelectedDate);
        public ICommand SearchCommand => new DelegateCommand(Search);
        #endregion
        private readonly IDialogService _dialogService;
        private readonly ICaseService _caseService;
        private readonly IRegionManager _regionManager;
        private readonly IDictionaryService _dictionaryService;
        public CaseListViewModel(IDictionaryService dictionaryService, IUserSessionService userSession, ICaseService caseService, IDialogService dialogService, IEventAggregator eventAggregator, IRegionManager regionManager)
            : base(eventAggregator, userSession)
        {
            _dialogService = dialogService;
            _caseService = caseService;
            _regionManager = regionManager;
            _dictionaryService = dictionaryService;
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            DictionaryList.Value = _dictionaryService.GetDictionaryList((int)DataType.JCXM);
            //进入页面时加载数据 
            InitDate();
        }
        private void Search()
        {
            InitDate();
        }
        private void InitDate()
        {
            if (_startDate == null && _endDate != null)
            {
                Core.Dialogs.Dialog.Error("请选择起始时间");
                return;
            }
            else if (_startDate != null && _endDate == null)
            {
                Core.Dialogs.Dialog.Error("请选择结束时间");
                return;
            }
            else if (_startDate != null && _endDate != null && string.Compare(_startDate, _endDate) > 0)
            {
                Core.Dialogs.Dialog.Error("起始时间不能大于结束时间");
                return;
            }
            string type = CurrentType.Value == null ? null : CurrentType.Value.Name;
            PageIndex.Value = 1;
            var total = _caseService.GetCaseListTotal(_startDate, _endDate, 0, SearchKeyModel.Value.PatientName, SearchKeyModel.Value.DoctorName, type);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            CaseList = _caseService.GetCaseList(PageIndex.Value, PageSize, _startDate, _endDate, 0, SearchKeyModel.Value.PatientName, SearchKeyModel.Value.DoctorName, type);
        }
        private void PageIndexChange()
        {
            string type = CurrentType.Value == null ? null : CurrentType.Value.Name;
            CaseList = _caseService.GetCaseList(PageIndex.Value, PageSize, _startDate, _endDate, 0, SearchKeyModel.Value.PatientName, SearchKeyModel.Value.DoctorName, type);
        }
        private void EditCase(CaseViewModel model)
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.EditCaseAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            var patientModel = _caseService.GetPatient(model.PatientNumber);
            var parameter = new EditCaseDialogViewModel.Parameter(patientModel, model);
            _dialogService.ShowDialog(NavigateViewConfig.EditCaseDialogView, new DialogParameters() { { "parameter", parameter } }, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void DeleteCase(CaseViewModel model)
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.DeleteCaseAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            if (model == null)
            {
                Core.Dialogs.Dialog.Error("请选择要删除的病例");
                return;
            }
            if (Core.Dialogs.Dialog.Confirm($"确定要删除{model.VisitNumber}?"))
            {
                model.State = 0;
                var msg = _caseService.DeleteCase(model);
                if (msg == "ok")
                {
                    InitDate();
                    Core.Dialogs.Dialog.Info($"{model.VisitNumber}病例删除成功", true);
                }
                else
                {
                    Core.Dialogs.Dialog.Error(msg, true);
                }
            }
        }
        private void SelectedCase(CaseViewModel caseView)
        {
            //CurrentPatient.Value = _caseService.GetPatient(caseView.PatientNumber);
            //CurrentCase.Value = _caseService.GetCaseModel(caseView.VisitNumber);

            //跳转页面 加载模块
            var visitResult = _caseService.GetVisitResult(caseView.VisitNumber);
            if (visitResult == null)
            {
                Core.Dialogs.Dialog.Error("未找到检查记录");
                return;
            }
            var parameter = new VisitReportInfoViewModel.Parameter(caseView, visitResult);
            _regionManager.RequestNavigate(NavigateViewConfig.MainContext, NavigateViewConfig.VisitReportInfoView, new NavigationParameters() { { "parameter", parameter } });
            //var parameter = new CaseReportViewModel.Parameter(caseView);
            //_regionManager.RequestNavigate(NavigateViewConfig.MainContext, NavigateViewConfig.CaseReportView, new NavigationParameters() { { "parameter", parameter } });
            //_eventAggregator.GetEvent<NavigateRequestedEvent>().Publish(ModuleType.CaseReportView);
        }
        private void SelectedDate(string dateType)
        {
            switch (dateType)
            {
                case "当天":
                    StartDate = DateTime.Now;
                    EndDate = DateTime.Now;
                    break;
                case "本月":
                    StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    EndDate = DateTime.Now;
                    break;
                case "本年":
                    StartDate = new DateTime(DateTime.Now.Year, 1, 1);
                    EndDate = DateTime.Now;
                    break;
            }
        }
        public class SearchTypes : BindableBase
        {
            private string _patientName;
            public string PatientName
            {
                get => _patientName;
                set => SetProperty(ref _patientName, value);
            }
            private string _doctorName;
            public string DoctorName
            {
                get => _doctorName;
                set => SetProperty(ref _doctorName, value);
            }
        }
    }
}
