using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBModels.Authoritys;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.DBService.DBModels.User;
using DBBaseLibrary.DBAdapter;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.ViewModels.Settings
{
    public class EditUserAuthorityDialogViewModel : ConfirmDialogViewModel
    {
        #region 定义属性
        public BindObject<UserAuthorityViewModel> CurrentModel { get; } = new UserAuthorityViewModel();
        #endregion
        #region 定义方法
        #endregion
        private readonly IDictionaryService _dictionaryService;
        public EditUserAuthorityDialogViewModel(IDictionaryService dictionaryService)
        {
            _dictionaryService = dictionaryService;
        }
        public override void Confirm()
        {
            if (CurrentModel.Value != null)
            {
                var type = CurrentModel.Value.GetType();
                var dictionarys = _dictionaryService.GetRoleDictionaries(CurrentModel.Value.Role);
                foreach (var dictionary in dictionarys)
                {
                    PropertyInfo propertyInfo = type.GetProperty($"{dictionary.Alias}", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                    if (propertyInfo != null)
                    {
                        object temp = propertyInfo.GetValue(CurrentModel.Value);
                        int value = temp != null ? int.Parse(temp.ToString()) : 0;
                        _dictionaryService.AddOrUpdateUserAuthority(CurrentModel.Value.UserName, dictionary.DictionatyId, value);
                    }
                }
                Core.Dialogs.Dialog.Info("保存成功", $"{CurrentModel.Value.UserName}权限修改成功");
                var result = new DialogResult(ButtonResult.OK);
                OnRequestClose(result);
            }
        }

        public override void InitData(IDialogParameters parameters)
        {
            if (parameters.TryGetValue("parameter", out Parameter parameter) && parameter != null)
            {
                DialogTitle = "编辑用户权限";
                CurrentModel.Value = parameter._model;
            }
        }
        public class Parameter
        {
            public bool _isEdit = true;
            public UserAuthorityViewModel _model;
            public Parameter(UserAuthorityViewModel model)
            {
                _model = model;
            }
        }
    }
}
