using ColposcopeManager.Configs;
using ColposcopeManager.Event;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IRegionManager _regionManager;
        private readonly IEventAggregator _eventAggregator;
        private ModuleType currentModule = ModuleType.IndexView;
        public ModuleType CurrentModule
        {
            get => currentModule;
            set
            {
                string navigateView;
                switch (value)
                {
                    case ModuleType.IndexView:
                        navigateView = NavigateViewConfig.IndexView;
                        break;
                    case ModuleType.CaseReportView:
                        navigateView = NavigateViewConfig.CaseReportView;
                        break;
                    default:
                        return;
                }
                //跳转页面 加载模块
                _regionManager.RequestNavigate(NavigateViewConfig.MainContext, navigateView, callBack =>
                {
                    if (callBack.Result ?? false)
                    {
                        SetProperty(ref currentModule, value);
                    }
                });
            }
        }
        public MainWindowViewModel(IEventAggregator eventAggregator, IRegionManager regionManager)
        {
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _eventAggregator.GetEvent<NavigateRequestedEvent>().Subscribe(NavigateRequested);
        }
        private void NavigateRequested(ModuleType type)
        {
            CurrentModule = type;
            RaisePropertyChanged(nameof(CurrentModule));
        }
    }
}
