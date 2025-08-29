using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBDals.Patients;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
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

namespace ColposcopeManager.ViewModels.PatientManage
{
    public class PatientIndexViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        public BindObject<SearchTypes> SearchKeyModel { get; } = new SearchTypes();
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private List<PatientViewModel> _patientList;
        public List<PatientViewModel> PatientList
        {
            get => _patientList;
            set => SetProperty(ref _patientList, value);
        }
        private int PageSize = 32;
        #endregion
        #region 定义方法
        public ICommand AddPatientCommand { get; }
        public ICommand EditPatientCommand { get; }
        public ICommand DeletePatientCommand { get; }
        public ICommand SelectedPatientCommand { get; }
        public ICommand SearchCommand => new DelegateCommand(Search);
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        #endregion
        private readonly IDialogService _dialogService;
        private readonly IPatientService _patientService;
        private readonly IDictionaryService _dictionaryService;
        public PatientIndexViewModel(IDictionaryService dictionaryService, IUserSessionService userSession, IPatientService patientService, IDialogService dialogService, IEventAggregator eventAggregator)
            : base(eventAggregator, userSession)
        {
            _dialogService = dialogService;
            _patientService = patientService;
            _dictionaryService = dictionaryService;
            AddPatientCommand = new DelegateCommand(AddPatient);
            EditPatientCommand = new DelegateCommand(EditPatient);
            DeletePatientCommand = new DelegateCommand(DeletePatient);
            SelectedPatientCommand = new DelegateCommand<PatientViewModel>(SelectedPatient);
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            //进入页面时加载数据 
            CurrentPatient.Value = null;
            InitDate();
        }
        private void InitDate()
        {
            PageIndex.Value = 1;
            var total = _patientService.GetPatientListTotal(SearchKeyModel.Value.PatientName, SearchKeyModel.Value.DoctorName);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            PatientList = _patientService.GetPatientList(PageIndex.Value, PageSize, SearchKeyModel.Value.PatientName, SearchKeyModel.Value.DoctorName);
        }
        private void Search()
        {
            InitDate();
        }
        private void PageIndexChange()
        {
            PatientList = _patientService.GetPatientList(PageIndex.Value, PageSize, SearchKeyModel.Value.PatientName, SearchKeyModel.Value.DoctorName);
        }
        private void AddPatient()
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.AddPatientAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            _dialogService.ShowDialog(NavigateViewConfig.EditPatientDialogView, null, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void EditPatient()
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.EditPatientAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            if (CurrentPatient.Value == null || string.IsNullOrWhiteSpace(CurrentPatient.Value.PatientNumber))
            {
                Core.Dialogs.Dialog.Error("请选择要修改的患者");
                return;
            }
            _dialogService.ShowDialog(NavigateViewConfig.EditPatientDialogView, new DialogParameters() {
                { "parameter", new EditPatientDialogViewModel.Parameter(CurrentPatient.Value) } }, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void SelectedPatient(PatientViewModel patientView)
        {
            CurrentPatient.Value = patientView;
        }
        private void DeletePatient()
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.DeletePatientAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            if (CurrentPatient.Value == null || string.IsNullOrWhiteSpace(CurrentPatient.Value.PatientNumber))
            {
                Core.Dialogs.Dialog.Error("请选择要删除的患者");
                return;
            }
            if (Core.Dialogs.Dialog.Confirm($"确定要删除{CurrentPatient.Value.Name}?"))
            {
                CurrentPatient.Value.State = 0;
                var msg = _patientService.DeletePatient(CurrentPatient.Value);
                if (msg == "ok")
                {
                    InitDate();
                    Core.Dialogs.Dialog.Info("删除成功", $"成功删除{CurrentPatient.Value.Name}");
                }
                else
                {
                    Core.Dialogs.Dialog.Info("删除失败", $"{CurrentPatient.Value.Name}删除失败");
                }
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
