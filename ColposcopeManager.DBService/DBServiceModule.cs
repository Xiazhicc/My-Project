
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBDals.Patients;
using ColposcopeManager.DBService.DBDals.Systems;
using ColposcopeManager.DBService.DBDals.User;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;

namespace ColposcopeManager.DBService
{
    public class DBServiceModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            var regionManager = containerProvider.Resolve<IRegionManager>();
            // 可以在这里注册区域视图
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<IMenuService, MenuService>();
            containerRegistry.RegisterSingleton<IUserService, UserService>();
            containerRegistry.RegisterSingleton<IPatientService, PatientService>();
            containerRegistry.RegisterSingleton<ICaseService, CaseService>();
            containerRegistry.RegisterSingleton<IDictionaryService, DictionaryService>();
            containerRegistry.RegisterSingleton<IVisitImagesService, VisitImagesService>();
        }
    }
}
