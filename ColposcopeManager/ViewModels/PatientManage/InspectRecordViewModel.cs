using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Systems;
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
using System.Windows.Input;
using System.Xml.Linq;

namespace ColposcopeManager.ViewModels.PatientManage
{
    public class InspectRecordViewModel : DockViewModel
    {
        #region 定义属性
        private List<CaseViewModel> _caseList;
        public List<CaseViewModel> CaseList
        {
            get => _caseList;
            set => SetProperty(ref _caseList, value);
        }
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private int PageSize = 32;
        #endregion
        #region 定义方法
        public DelegateCommand CloseCommand { get; }
        public ICommand AddCaseCommand { get; }
        public ICommand EditCaseCommand => new DelegateCommand(EditCase);
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        #endregion
        private readonly IDialogService _dialogService;
        private readonly ICaseService _caseService;
        public InspectRecordViewModel(IUserSessionService userSession, ICaseService caseService, IDialogService dialogService, IEventAggregator eventAggregator)
            : base(eventAggregator, userSession)
        {
            _dialogService = dialogService;
            _caseService = caseService;
            AddCaseCommand = new DelegateCommand(AddCase);
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            //进入页面时加载数据 
            InitDate();
        }
        private void InitDate()
        {
            PageIndex.Value = 1;
            var total = _caseService.GetCaseListTotal(null, null, 1);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            CaseList = _caseService.GetCaseList(PageIndex.Value, PageSize, null, null, 1);
        }
        private void PageIndexChange()
        {
            CaseList = _caseService.GetCaseList(PageIndex.Value, PageSize, null, null, 1);
        }
        private void AddCase()
        {
            _dialogService.ShowDialog(NavigateViewConfig.EditCaseDialogView, null, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void EditCase()
        {
            _dialogService.ShowDialog(NavigateViewConfig.EditCaseDialogView, null, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
    }
}
