using ColposcopeManager.Configs;
using ColposcopeManager.Core.Services;
using ColposcopeManager.DBService.DBDals.Systems;
using ColposcopeManager.DBService.DBDals.User;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.DBService.DBModels.Systems;
using ImTools;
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
using System.Windows;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels
{
    public class IndexViewModel : BindableBase
    {
        #region 定义属性
        private List<MenuItem> _menus;
        public List<MenuItem> Menus
        {
            get => _menus;
            set => SetProperty(ref _menus, value);
        }
        private string _currentmenu;
        public string CurrentMenu
        {
            get => _currentmenu;
            set => SetProperty(ref _currentmenu, value);
        }
        #endregion
        #region 定义方法
        public DelegateCommand CloseCommand { get; }
        public ICommand MenuItemCommand { get; }
        #endregion
        private readonly IEventAggregator _eventAggregator;
        private readonly IMenuService _menuService;
        private readonly IUserSessionService _userSession;
        private readonly IRegionManager _regionManager;
        public IndexViewModel(IMenuService menuService, IUserSessionService userSession, IEventAggregator eventAggregator, IRegionManager regionManager)
        {
            _menuService = menuService;
            _userSession = userSession;
            _eventAggregator = eventAggregator;
            _regionManager = regionManager;
            CloseCommand = new DelegateCommand(Close);
            MenuItemCommand = new DelegateCommand<SystemMenuModel>(OpenMenuItemView);
            Menus = new List<MenuItem>();
            var menuList = _menuService.GetMenuList(_userSession.CurrentUser.Role);
            if (menuList != null)
            {
                var temp = menuList.FindAll(c => c.ParentCode == "0");
                foreach (var item in temp)
                {
                    MenuItem menu = new MenuItem();
                    menu.MenuName = item.MenuName;
                    menu.MenuIcon = "icon-doctor1";
                    menu.Items = menuList.FindAll(c => c.ParentCode == item.MenuCode);
                    if (menu.Items != null && menu.Items.Count > 0)
                        Menus.Add(menu);
                }
            }
        }
        private void Close()
        {
            Application.Current.Shutdown();
        }
        private void OpenMenuItemView(SystemMenuModel menuModel)
        {
            if (menuModel != null && !string.IsNullOrWhiteSpace(menuModel.MenuView))
            {
                CurrentMenu = menuModel.MenuName;
                //跳转页面 加载模块
                _regionManager.RequestNavigate(NavigateViewConfig.DetailContext, menuModel.MenuView, callBack =>
                {
                    if (callBack.Result ?? false)
                    {
                    }
                });
            }
        }
        public class MenuItem
        {
            /// <summary>
            /// 菜单编码
            /// </summary>
            public string MenuCode { get; set; }
            /// <summary>
            /// 密码
            /// </summary>
            public string MenuName { get; set; }
            public string MenuIcon { get; set; }
            public List<SystemMenuModel> Items { get; set; }
        }
    }
}
