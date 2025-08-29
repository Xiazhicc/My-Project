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
        public BindObject<List<DictionaryModel>> TypeItems { get; } = new List<DictionaryModel>();
        public BindObject<List<DictionaryViewModel>> DictionaryList { get; } = new List<DictionaryViewModel>();
        public BindObject<DictionaryModel> CurrentType { get; } = new DictionaryModel();
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private int PageSize = 32;
        #endregion
        #region 定义方法
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        public ICommand AddCommand => new DelegateCommand(AddModel);
        public ICommand EditCommand => new DelegateCommand<DictionaryViewModel>(EditModel);
        public ICommand DeleteCommand => new DelegateCommand<DictionaryViewModel>(DeleteModel);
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
            TypeItems.Value = _dictionaryService.GetDictionaryList(0);
            TypeItems.Value.Insert(0, new DictionaryModel() { Id = 0, Name = "全部", Type = 0 });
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
            var total = _dictionaryService.GetDictionaryListTotal(type);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            DictionaryList.Value = _dictionaryService.GetDictionaryList(PageIndex.Value, PageSize, type);
        }
        private void PageIndexChange()
        {
            int type = CurrentType.Value == null ? 0 : CurrentType.Value.Id;
            DictionaryList.Value = _dictionaryService.GetDictionaryList(PageIndex.Value, PageSize, type);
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
        private void EditModel(DictionaryViewModel model)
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
        private void DeleteModel(DictionaryViewModel model)
        {
            if (!_dictionaryService.UserAuthorityState(_userSession.CurrentUser.UserName, AuthorityType.DeleteTermAuthority.ToString()))
            {
                Core.Dialogs.Dialog.Error("暂无权限，可联系管理员开通相关权限");
                return;
            }
            if (model == null)
            {
                Core.Dialogs.Dialog.Error("请选择要删除的术语");
                return;
            }
            if (Core.Dialogs.Dialog.Confirm($"确定要删除{model.Name}?"))
            {
                model.State = 0;
                if (_dictionaryService.DeleteDictionary(model))
                {
                    InitDate();
                    Core.Dialogs.Dialog.Info($"{model.Name}术语删除成功", true);
                }
            }
        }
    }
}
