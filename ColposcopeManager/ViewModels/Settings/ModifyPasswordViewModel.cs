using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.User;
using Prism.Commands;
using Prism.Events;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Settings
{
    public class ModifyPasswordViewModel : DockViewModel
    {
        #region 定义属性
        private string _OldPassword;
        /// <summary>
        /// 保存图片到本地路径
        /// </summary>
        public string OldPassword
        {
            get => _OldPassword;
            set => SetProperty(ref _OldPassword, value);
        }
        private string _NewPassword;
        /// <summary>
        /// 保存图片到本地路径
        /// </summary>
        public string NewPassword
        {
            get => _NewPassword;
            set => SetProperty(ref _NewPassword, value);
        }
        #endregion
        #region 定义方法
        public ICommand ConfirmCommand { get; }
        #endregion
        private readonly IUserService _userService;
        public ModifyPasswordViewModel(IUserService userService, IEventAggregator eventAggregator, IUserSessionService userSession) : base(eventAggregator, userSession)
        {
            ConfirmCommand = new DelegateCommand(SavePassword);
            _userService = userService;
        }
        private void SavePassword()
        {
            string errorMessage;
            if (string.IsNullOrWhiteSpace(OldPassword))
            {
                Core.Dialogs.Dialog.Error("旧密码不能为空");
                return;
            }
            if (!Validator.Required(NewPassword, "新密码", out errorMessage) || !Validator.RegexMatch(NewPassword, Validator.UserPasW, "密码只能以字母或数字开头,只能包含字母,数字,特殊字符_.*,长度在6-16之间", out errorMessage))
            {
                Core.Dialogs.Dialog.Error(errorMessage);
                return;
            }
            var us = _userService.GetUserModel(_userSession.CurrentUser.UserName);
            if (null != us)
            {
                if (us.Password != MD5Util.Md5_Lower32(OldPassword))
                {
                    Core.Dialogs.Dialog.Error("请输入正确的旧密码");
                    return;
                }
                if ("ok" != _userService.UpdateUserPassword(us.UserName, MD5Util.Md5_Lower32(NewPassword)))
                {
                    Core.Dialogs.Dialog.Error("保存失败");
                }
                else
                {
                    OldPassword = null;
                    NewPassword = null;
                    Core.Dialogs.Dialog.Info("保存成功", true);
                }
            }
        }
    }
}
