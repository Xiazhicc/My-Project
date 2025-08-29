using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBDals.Patients;
using ColposcopeManager.DBService.DBDals.User;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.DBService.DBModels.User;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.ViewModels.Doctors
{
    public class EditDoctorDialogViewModel : ConfirmDialogViewModel
    {
        #region 定义属性
        public BindObject<AccountModel> CurrentUser { get; } = new AccountModel();
        private string _birthdayString;
        public DateTime? Birthday
        {
            get => DateTime.TryParse(_birthdayString, out var date) ? date : (DateTime?)null;
            set => SetProperty(ref _birthdayString, value.ToString());
        }
        public BindObject<string> IDType { get; }
        public bool IsEdit = false;
        #endregion
        #region 定义方法
        #endregion
        private readonly IUserService _userService;
        private readonly IUserSessionService _userSession;
        public EditDoctorDialogViewModel(IUserService userService, IUserSessionService userSession)
        {
            _userService = userService;
            _userSession = userSession;
        }
        public bool ValidatePatient(AccountModel user, out string errorMessage)
        {
            if (!Validator.Required(user.UserName, "账号", out errorMessage) || !Validator.RegexMatch(user.UserName, Validator.Word, "账号以字母开头,只能包含数字和字母,长度在5-10之间", out errorMessage))
            {
                return false;
            }
            if (!Validator.Required(user.Password, "密码", out errorMessage) || !Validator.RegexMatch(user.Password, Validator.UserPasW, "密码只能以字母或数字开头,只能包含字母,数字,特殊字符_.*,长度在6-16之间", out errorMessage))
            {
                return false;
            }
            if (!Validator.Required(user.Name, "姓名", out errorMessage) || !Validator.RegexMatch(user.Name, Validator.NameRegex, "姓名只能包含汉字,英文,长度在1-10之间", out errorMessage))
            {
                return false;
            }
            if (_userService.IsExit("UserName", user.UserName))
            {
                errorMessage = "账号已存在，请重新输入";
                return false;
            }
            return true;
        }
        public override void Confirm()
        {
            string errorMsg = "";
            if (CurrentUser.Value != null)
            {
                if (!ValidatePatient(CurrentUser.Value, out errorMsg))
                {
                    Core.Dialogs.Dialog.Error(errorMsg);
                    return;
                }
                CurrentUser.Value.Role = 2;
                CurrentUser.Value.Password = MD5Util.Md5_Lower32(CurrentUser.Value.Password);
                _userService.AddUser(CurrentUser.Value);
                Core.Dialogs.Dialog.Info("保存成功", $"用户{CurrentUser.Value.Name}添加成功");
                var result = new DialogResult(ButtonResult.OK);
                OnRequestClose(result);
            }
        }

        public override void InitData(IDialogParameters parameters)
        {
            if (parameters.TryGetValue("parameter", out Parameter parameter))
            {
                IsEdit = true;
                DialogTitle = "用户信息";
                CurrentUser.Value = parameter._userModel;
            }
            else
            {
                DialogTitle = "新增用户";
                CurrentUser.Value = new AccountModel();
                CurrentUser.Value.Role = 1;
            }
        }
        public class Parameter
        {
            public bool _isEdit = true;
            public AccountModel _userModel;
            public Parameter(AccountModel userModel)
            {
                _userModel = userModel;
            }
        }
    }
}
