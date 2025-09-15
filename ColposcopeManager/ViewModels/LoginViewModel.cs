using ColposcopeManager.Core.Events;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBDals.User;
using ColposcopeManager.Views;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ColposcopeManager.ViewModels
{
    public class LoginViewModel : BindableBase
    {
        #region 定义属性
        public string UserName { get; set; }
        public string Password { get; set; } = "";
        public string _msg;
        public string Msg { get => _msg; set => SetProperty(ref _msg, value); }
        #endregion
        #region 定义方法
        public DelegateCommand LoginCommand { get; }
        public DelegateCommand CloseCommand { get; }
        #endregion
        private readonly IEventAggregator _eventAggregator;
        private readonly IUserService _userService;
        public LoginViewModel(IUserService userService, IUserSessionService userSession, IEventAggregator eventAggregator)
        {
            _userService = userService;
            _eventAggregator = eventAggregator;
            LoginCommand = new DelegateCommand(Login);
            CloseCommand = new DelegateCommand(Close);
        }
        private void Close()
        {
            Application.Current.Shutdown();
        }
        private async void Login()
        {
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
            {
                Core.Dialogs.Dialog.Error("用户名,密码不能为空");
                return;
            }
            DBService.DBModels.User.AccountModel userModel = new DBService.DBModels.User.AccountModel();
            userModel.UserName = UserName;
            userModel.Password = MD5Util.Md5_Lower32(Password);
            var user = await _userService.Login(userModel);
            if (user != null)
            {
                var user1 = new UserModel(user.UserName, user.Password, user.Role,user.Id);
                _eventAggregator.GetEvent<LoginSuccessEvent>().Publish(user1);
                Core.Dialogs.Dialog.Info(null, "登录成功", false);
            }
            else
            {
                Core.Dialogs.Dialog.Error("登录失败：用户名或密码错误", true);
            }
        }
    }
}
