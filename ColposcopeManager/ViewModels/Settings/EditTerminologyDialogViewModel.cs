using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using Prism.Commands;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Settings
{
    public class EditTerminologyDialogViewModel : ConfirmDialogViewModel
    {
        #region 定义属性
        public BindObject<VisitDictionaryViewModel> CurrentModel { get; } = new VisitDictionaryViewModel();
        public BindObject<List<VisitDictionaryViewModel>> TypeItems { get; } = new List<VisitDictionaryViewModel>();
        public BindObject<VisitDictionaryViewModel> CurrentType { get; } = new VisitDictionaryViewModel();
        #endregion
        #region 定义方法
        #endregion
        private readonly IDictionaryService _dictionaryService;
        public EditTerminologyDialogViewModel(IDictionaryService dictionaryService)
        {
            _dictionaryService = dictionaryService;
        }
        public override void Confirm()
        {
            if (CurrentType.Value == null || CurrentType.Value.Id <= 0)
            {
                Core.Dialogs.Dialog.Error("请选择所属类型");
                return;
            }
            CurrentModel.Value.ParentId = CurrentType.Value.Id;
            CurrentModel.Value.TypeName = CurrentType.Value.TypeName;
            CurrentModel.Value.Type = CurrentType.Value.Type;
            if (CurrentModel.Value.Id > 0)
            {
                _dictionaryService.UpdateDictionary(CurrentModel.Value);
                Core.Dialogs.Dialog.Info("保存成功", $"{CurrentModel.Value.DictionaryName}术语修改成功");
            }
            else
            {
                _dictionaryService.AddVisitDictionary(CurrentModel.Value);
                Core.Dialogs.Dialog.Info("保存成功", $"{CurrentModel.Value.DictionaryName}术语添加成功");
            }
            var result = new DialogResult(ButtonResult.OK);
            OnRequestClose(result);
        }

        public override void InitData(IDialogParameters parameters)
        {
            TypeItems.Value = _dictionaryService.GetVisitDictionary(0);
            if (parameters.TryGetValue("parameter", out Parameter parameter) && parameter != null)
            {
                DialogTitle = "编辑术语";
                CurrentModel.Value = parameter._model;
                CurrentType.Value = TypeItems.Value.Find(c => c.Id == CurrentModel.Value.ParentId);
            }
            else
                DialogTitle = "添加术语";
        }
        public class Parameter
        {
            public bool _isEdit = true;
            public VisitDictionaryViewModel _model;
            public Parameter(VisitDictionaryViewModel model)
            {
                _model = model;
            }
        }
    }
}
