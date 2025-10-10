using ColposcopeManager.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBDals.User;
using ColposcopeManager.ViewModels;
using ColposcopeManager.ViewModels.Cases;
using ColposcopeManager.ViewModels.Cases.TodayInspect;
using ColposcopeManager.ViewModels.Doctors;
using ColposcopeManager.ViewModels.PatientManage;
using ColposcopeManager.ViewModels.Settings;
using ColposcopeManager.ViewModels.Visits;
using ColposcopeManager.Views;
using ColposcopeManager.Views.Cases;
using ColposcopeManager.Views.Cases.TodayInspect;
using ColposcopeManager.Views.Doctors;
using ColposcopeManager.Views.PatientManage;
using ColposcopeManager.Views.Settings;
using ColposcopeManager.Views.Visits;
using Example;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ColposcopeManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            var mainWindow = Container.Resolve<MainWindow>();
            // 先不创建主窗口，先显示登录窗口
            return mainWindow;
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
        }
        /// <summary>
        /// 程序入口，如果是debug启动则跳过登录
        /// </summary>
        protected override void OnInitialized()
        {
            try
            {
#if DEBUG && true
                LoginView loginView = Container.Resolve<LoginView>();
                if (loginView.ShowDialog() is true)
                {
                    // 登录成功，显示主窗口
                    base.OnInitialized();
                    NLogger.Instance.Info("登录成功");
                    AppConfigHelper.InitAppConfig();
                }
                //if (loginView.ShowDialog() is true)
                //{
                //    base.OnInitialized();
                //    var regionManager = Container.Resolve<IRegionManager>();
                //    regionManager.RequestNavigate("ContentRegion", "HomeView");
                //}
                //else
                //{
                //    Current.Shutdown();
                //}
#else
            				Login loginView = IocManager.Resolve<Login>();
            				if (!(loginView.ShowDialog() is true))
            				{
            					return;
            				}
            				base.OnInitialized();
#endif
            }

            catch (Exception ex)
            {
                NLogger.Instance.Error(ex);
            }
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            ////注册服务单例
            containerRegistry.RegisterSingleton<INLogger, NLogger>();
            containerRegistry.RegisterSingleton<IUserSessionService, UserSessionService>();
            // 注册对话框服务
            containerRegistry.RegisterForNavigation<LoginView, LoginViewModel>(NavigateViewConfig.LoginView);
            containerRegistry.RegisterForNavigation<IndexView, IndexViewModel>(NavigateViewConfig.IndexView);
            containerRegistry.RegisterForNavigation<PatientIndexView, PatientIndexViewModel>(NavigateViewConfig.PatientIndexView);
            containerRegistry.RegisterForNavigation<DoctorIndexView, DoctorIndexViewModel>(NavigateViewConfig.DoctorIndexView);
            containerRegistry.RegisterForNavigation<InspectRecordView, InspectRecordViewModel>(NavigateViewConfig.InspectRecordView);
            containerRegistry.RegisterForNavigation<TodayInspectIndexView, TodayInspectIndexViewModel>(NavigateViewConfig.TodayInspectIndexView);
            containerRegistry.RegisterForNavigation<TodayCaseView, TodayCaseViewModel>(NavigateViewConfig.TodayCaseView);
            containerRegistry.RegisterForNavigation<FollowUpCaseView, FollowUpCaseViewModel>(NavigateViewConfig.FollowUpCaseView);
            containerRegistry.RegisterForNavigation<CaseListView, CaseListViewModel>(NavigateViewConfig.CaseListView);
            containerRegistry.RegisterForNavigation<CaseReportView, CaseReportViewModel>(NavigateViewConfig.CaseReportView);
            containerRegistry.RegisterForNavigation<EditVisitReportView, EditVisitReportViewModel>(NavigateViewConfig.EditVisitReportView);
            containerRegistry.RegisterForNavigation<VisitReportInfoView, VisitReportInfoViewModel>(NavigateViewConfig.VisitReportInfoView);
            containerRegistry.RegisterForNavigation<TerminologyIndexView, TerminologyIndexViewModel>(NavigateViewConfig.TerminologyIndexView);
            containerRegistry.RegisterForNavigation<UserAuthorityIndexView, UserAuthorityIndexViewModel>(NavigateViewConfig.UserAuthorityIndexView);
            containerRegistry.RegisterForNavigation<VisitIndexView, VisitIndexViewModel>(NavigateViewConfig.VisitIndexView);
            containerRegistry.RegisterForNavigation<SystemSettngView, SystemSettngViewModel>(NavigateViewConfig.SystemSettngView);
            //注册半透明对话框窗口
            containerRegistry.RegisterDialogWindow<Core.Dialogs.DialogViewModelBase>(NavigateViewConfig.DialogViewModelBase);
            containerRegistry.RegisterDialog<EditCaseDialog, EditCaseDialogViewModel>(NavigateViewConfig.EditCaseDialogView);
            containerRegistry.RegisterDialog<EditFollowUpCaseDialog, EditFollowUpCaseDialogViewModel>(NavigateViewConfig.EditFollowUpCaseDialogView);
            containerRegistry.RegisterDialog<EditPatientDialog, EditPatientDialogViewModel>(NavigateViewConfig.EditPatientDialogView);
            containerRegistry.RegisterDialog<EditDoctorDialog, EditDoctorDialogViewModel>(NavigateViewConfig.EditDoctorDialogView);
            containerRegistry.RegisterDialog<EditVisitReportDialog, EditVisitReportDialogViewModel>(NavigateViewConfig.EditVisitReportDialogView);
            containerRegistry.RegisterDialog<EditTerminologyDialog, EditTerminologyDialogViewModel>(NavigateViewConfig.EditTerminologyDialogView);
            containerRegistry.RegisterDialog<EditUserAuthorityDialog, EditUserAuthorityDialogViewModel>(NavigateViewConfig.EditUserAuthorityDialogView);
            //// 注册
            //containerRegistry.RegisterForNavigation<HomeView>();
            //// 注册对话框服务
            //containerRegistry.RegisterDialog<Views.Dialogs.PatientDialog, PatientDialogViewModel>("PatientDialog");
            //containerRegistry.Register<IModuleLoader, ModuleLoader>();
            //containerRegistry.RegisterSingleton<Services.IAccountService, Services.AccountService>();
        }
        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            moduleCatalog.AddModule<DBService.DBServiceModule>(InitializationMode.WhenAvailable);
            //moduleCatalog.AddModule<ReportConter.ReportConterModule>(InitializationMode.OnDemand);
            //moduleCatalog.AddModule<RehabTrain.RehabTrainModule>(InitializationMode.OnDemand);
        }
        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();
            ViewModelLocationProvider.Register<MainWindow, MainWindowViewModel>();
        }
    }

}
