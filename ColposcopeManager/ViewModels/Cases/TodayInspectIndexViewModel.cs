using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using Google.Protobuf.WellKnownTypes;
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

namespace ColposcopeManager.ViewModels.Cases
{
    public class TodayInspectIndexViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<string> CurrentTab { get; } = "TodayCaseView";
        #endregion
        #region 定义方法
        public ICommand SelectedTabCommand => new DelegateCommand<string>(SelectedTab);
        #endregion
        private readonly IDialogService _dialogService;
        private readonly IRegionManager _regionManager;
        public TodayInspectIndexViewModel(IUserSessionService userSession, IRegionManager regionManager, IDialogService dialogService, IEventAggregator eventAggregator)
            : base(eventAggregator, userSession)
        {
            _dialogService = dialogService;
            _regionManager = regionManager;
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            //进入页面时加载数据 
            InitDate();
        }
        private void InitDate()
        {
            SelectedTab(CurrentTab.Value);
        }
        private void SelectedTab(string navigateView)
        {
            CurrentTab.Value = navigateView;
            //跳转页面 加载模块
            _regionManager.RequestNavigate(NavigateViewConfig.TodayInspectIndexContext, navigateView, callBack =>
            {
                if (callBack.Result ?? false)
                {
                }
            });
        }
    }
}
