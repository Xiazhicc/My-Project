using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.DBService.DBDals.Dictionarys;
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
        public BindObject<string> CurrentType { get; } = "";
        public VisitDictionaryViewModel ParentModel;
        public BindObject<bool> IsBackPreLevel { get; } = false;
        public List<VisitDictionaryViewModel> VisitDictionaryList;
        #endregion
        #region 定义方法
        public DelegateCommand ReturnPreLevelCommand { get; }
        public ICommand SelectVisitItemCommand { get; }
        #endregion
        private readonly IDictionaryService _dictionaryService;
        public EditTerminologyDialogViewModel(IDictionaryService dictionaryService)
        {
            _dictionaryService = dictionaryService;
            SelectVisitItemCommand = new DelegateCommand<VisitDictionaryViewModel>(SelectVisitItem);
            ReturnPreLevelCommand = new DelegateCommand(ReturnPreLevel);
        }
        public override void Confirm()
        {
            if (string.IsNullOrWhiteSpace(CurrentType.Value))
            {
                Core.Dialogs.Dialog.Error("请选择所属类型");
                return;
            }
            if (string.IsNullOrWhiteSpace(CurrentModel.Value.DictionaryName) || CurrentModel.Value.DictionaryName.Length > 20)
            {
                Core.Dialogs.Dialog.Error("术语名称不能为空且不能超过20个字符");
                return;
            }
            CurrentModel.Value.ParentId = ParentModel != null ? ParentModel.Id : 0;
            CurrentModel.Value.TypeName = CurrentType.Value;
            if (CurrentType.Value == "描述")
            {
                CurrentModel.Value.Type = "1";
                if (!string.IsNullOrWhiteSpace(CurrentModel.Value.DictionaryContent) && CurrentModel.Value.DictionaryContent.Length > 500)
                {
                    Core.Dialogs.Dialog.Error("描述术语内容不能超过500个字符");
                    return;
                }
            }
            else
            {
                CurrentModel.Value.Type = "2";
                if (!string.IsNullOrWhiteSpace(CurrentModel.Value.DictionaryContent) && CurrentModel.Value.DictionaryContent.Length > 150)
                {
                    Core.Dialogs.Dialog.Error("意见术语内容不能超过150个字符");
                    return;
                }
            }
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
            VisitDictionaryList = _dictionaryService.GetVisitDictionary();
            TypeItems.Value = VisitDictionaryList.FindAll(c => c.ParentId == 0);
            if (parameters.TryGetValue("parameter", out Parameter parameter) && parameter != null)
            {
                DialogTitle = "编辑术语";
                CurrentModel.Value = parameter._model;
                CurrentType.Value = CurrentModel.Value.Type == "1" ? "描述" : "意见";
            }
            else
            {
                DialogTitle = "添加术语";
            }
        }
        private void SelectVisitItem(VisitDictionaryViewModel model)
        {
            if (model != null)
            {
                var temp = VisitDictionaryList.FindAll(c => c.ParentId == model.Id && c.Type == "1");
                if (temp != null && temp.Count > 0)
                {
                    ParentModel = model;
                    TypeItems.Value = temp;
                    IsBackPreLevel.Value = true;
                }
                else
                {
                    if (!model.IsSelected)
                    {
                        TypeItems.Value.ForEach(c => c.IsSelected = false);
                        model.IsSelected = true;
                        ParentModel = model;
                    }
                    else
                    {
                        model.IsSelected = false;
                        ParentModel = null;
                    }
                }
            }
        }
        private void ReturnPreLevel()
        {
            var item = VisitDictionaryList.Find(c => c.Id == TypeItems.Value.First().ParentId);
            if (item.ParentId == 0)
            {
                IsBackPreLevel.Value = false;
                TypeItems.Value = VisitDictionaryList.FindAll(c => c.ParentId == item.ParentId);
            }
            TypeItems.Value = VisitDictionaryList.FindAll(c => c.ParentId == item.ParentId && c.Type == "1");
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
