using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBDals.Patients;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Cases.TodayInspect
{
    public class FollowUpCaseViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<CaseViewModel> LastCase { get; } = new BindObject<CaseViewModel>();
        public BindObject<CaseViewModel> CurrentCase { get; } = new BindObject<CaseViewModel>();
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        private List<PatientModel> _patients;
        public List<PatientModel> PatientList
        {
            get => _patients;
            set => SetProperty(ref _patients, value);
        }
        private List<CaseViewModel> _caseList;
        public List<CaseViewModel> CaseList
        {
            get => _caseList;
            set => SetProperty(ref _caseList, value);
        }
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private int PageSize = 32;
        private string StartDate = DateTime.Now.ToString("yyyy/MM/dd");
        #endregion
        #region 定义方法
        public ICommand AddCaseCommand { get; }
        public ICommand EditCaseCommand => new DelegateCommand(EditCase);
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        public ICommand SelectedCaseCommand => new DelegateCommand<CaseViewModel>(SelectedCase);
        public ICommand SelectedCommand => new DelegateCommand(SelectedPatient);
        #endregion
        private readonly IDialogService _dialogService;
        private readonly ICaseService _caseService;
        private readonly IPatientService _patientService;
        public FollowUpCaseViewModel(IPatientService patientService, ICaseService caseService, IDialogService dialogService, IEventAggregator eventAggregator) : base(eventAggregator)
        {
            _dialogService = dialogService;
            _caseService = caseService;
            _patientService = patientService;
            AddCaseCommand = new DelegateCommand(AddCase);
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            PatientList = _patientService.GetPatientAll();
            //进入页面时加载数据 
            InitDate();
        }
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            CurrentCase.Value = null;
            LastCase.Value = null;
            CurrentPatient.Value = null;
        }
        private void InitDate()
        {
            PageIndex.Value = 1;
            var total = _caseService.GetCaseListTotal(StartDate, StartDate, 2);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            CaseList = _caseService.GetCaseList(PageIndex.Value, PageSize, StartDate, StartDate, 2);
        }
        private void SelectedPatient()
        {
            if (CurrentPatient.Value != null)
            {
                LastCase.Value = _caseService.GetPatientCaseModel(CurrentPatient.Value.PatientNumber);
            }
        }
        private void PageIndexChange()
        {
            CaseList = _caseService.GetCaseList(PageIndex.Value, PageSize, StartDate, StartDate, 2);
        }
        private void AddCase()
        {
            var parameter = new EditFollowUpCaseDialogViewModel.Parameter(CurrentPatient.Value, null, LastCase.Value);
            _dialogService.ShowDialog(NavigateViewConfig.EditFollowUpCaseDialogView, new DialogParameters() { { "parameter", parameter } }, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void EditCase()
        {
            var patientModel = _caseService.GetPatient(CurrentCase.Value.PatientNumber);
            var parameter = new EditFollowUpCaseDialogViewModel.Parameter(patientModel, CurrentCase.Value, LastCase.Value);
            _dialogService.ShowDialog(NavigateViewConfig.EditFollowUpCaseDialogView, new DialogParameters() { { "parameter", parameter } }, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void SelectedCase(CaseViewModel caseView)
        {
            CurrentCase.Value = caseView;
        }
    }
}
