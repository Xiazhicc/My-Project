using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBDals.User;
using ColposcopeManager.DBService.DBModels.Authoritys;
using ColposcopeManager.DBService.DBModels.Dictionarys;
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
    public class UserAuthorityIndexViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<List<DictionaryModel>> TypeItems { get; } = new List<DictionaryModel>();
        public BindObject<List<UserAuthorityViewModel>> DictionaryList { get; } = new List<UserAuthorityViewModel>();
        public BindObject<DictionaryModel> CurrentType { get; } = new DictionaryModel();
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private int PageSize = 20;
        #endregion
        #region 定义方法
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        public ICommand EditCommand => new DelegateCommand<UserAuthorityViewModel>(EditModel);
        #endregion
        private readonly IUserService _userService;
        private readonly IDictionaryService _dictionaryService;
        private readonly IDialogService _dialogService;
        public UserAuthorityIndexViewModel(IUserSessionService userSession, IUserService userService, IDictionaryService dictionaryService, IDialogService dialogService, IEventAggregator eventAggregator)
            : base(eventAggregator, userSession)
        {
            _userService = userService;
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
        private void InitDate()
        {
            PageIndex.Value = 1;
            int type = CurrentType.Value == null ? 0 : CurrentType.Value.Id;
            var total = _userService.GetUserListTotal(null);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            DictionaryList.Value = _dictionaryService.GetUserAuthorities(PageIndex.Value, PageSize);
        }
        private void PageIndexChange()
        {
            int type = CurrentType.Value == null ? 0 : CurrentType.Value.Id;
            DictionaryList.Value = _dictionaryService.GetUserAuthorities(PageIndex.Value, PageSize);
        }
        private void EditModel(UserAuthorityViewModel model)
        {
            var parameter = new EditUserAuthorityDialogViewModel.Parameter(model);
            _dialogService.ShowDialog(NavigateViewConfig.EditUserAuthorityDialogView, new DialogParameters() { { "parameter", parameter } }, result =>
            {
                InitDate();
            }, NavigateViewConfig.DialogViewModelBase);
        }
    }
}
