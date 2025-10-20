using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.ViewModels.Cases;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Settings
{
    public class TerminologyIndexViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<VisitDictionaryViewModel> CurrentType { get; } = new VisitDictionaryViewModel();
        public BindObject<List<VisitDictionaryViewModel>> TypeItems { get; } = new List<VisitDictionaryViewModel>();
        public BindObject<List<VisitDictionaryViewModel>> DictionaryList { get; } = new List<VisitDictionaryViewModel>();
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private int PageSize = 32;
        #endregion
        #region 定义方法
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        public ICommand AddCommand => new DelegateCommand(AddModel);
        public ICommand EditCommand => new DelegateCommand<VisitDictionaryViewModel>(EditModel);
        public ICommand DeleteCommand => new DelegateCommand<VisitDictionaryViewModel>(DeleteModel);
        public ICommand SearchCommand => new DelegateCommand(Search);
        #endregion
        private readonly IDictionaryService _dictionaryService;
        private readonly IDialogService _dialogService;
        public TerminologyIndexViewModel(IDictionaryService dictionaryService, IUserSessionService userSession, IDialogService dialogService, IEventAggregator eventAggregator)
            : base(eventAggregator, userSession)
        {
            _dialogService = dialogService;
            _dictionaryService = dictionaryService;
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            //进入页面时加载数据
            TypeItems.Value = _dictionaryService.GetVisitDictionary(0);
            TypeItems.Value.Insert(0, new VisitDictionaryViewModel() { Id = 0, DictionaryName = "全部", Type = "0" });
            InitDate();
        }
        private void Search()
        {
            InitDate();
        }
        private void InitDate()
        {
            PageIndex.Value = 1;
            int type = CurrentType.Value == null ? 0 : CurrentType.Value.Id;
            var total = _dictionaryService.GetVisitDictionaryListTotal(type);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            var list = _dictionaryService.GetVisitDictionaryList(PageIndex.Value, PageSize, type);
            list.ForEach(c => c.ParentDictionaryName = TypeItems.Value.Find(c1 => c1.Id == c.ParentId).DictionaryName);
            DictionaryList.Value = list;
        }
        private void PageIndexChange()
        {
            int type = CurrentType.Value == null ? 0 : CurrentType.Value.Id;
            var list = _dictionaryService.GetVisitDictionaryList(PageIndex.Value, PageSize, type);
            list.ForEach(c => c.ParentDictionaryName = TypeItems.Value.Find(c1 => c1.Id == c.ParentId).DictionaryName);
            DictionaryList.Value = list;
        }
        private void AddModel()
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.AddTermAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            _dialogService.ShowDialog(NavigateViewConfig.EditTerminologyDialogView, null, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void EditModel(VisitDictionaryViewModel model)
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.EditTermAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            var parameter = new EditTerminologyDialogViewModel.Parameter(model);
            _dialogService.ShowDialog(NavigateViewConfig.EditTerminologyDialogView, new DialogParameters() { { "parameter", parameter } }, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void DeleteModel(VisitDictionaryViewModel model)
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.DeleteTermAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            if (model == null)
            {
                Core.Dialogs.Dialog.Error("请选择要删除的内容");
                return;
            }
            if (Core.Dialogs.Dialog.Confirm($"确定要删除{model.DictionaryName}?"))
            {
                model.State = 0;
                if (_dictionaryService.DeleteDictionary(model))
                {
                    InitDate();
                    Core.Dialogs.Dialog.Info($"{model.DictionaryName}删除成功", true);
                }
            }
        }
    }
}
