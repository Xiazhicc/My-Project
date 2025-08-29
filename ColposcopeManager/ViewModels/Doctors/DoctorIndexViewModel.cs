using ColposcopeManager.Configs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBDals.User;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.DBService.DBModels.User;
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
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Doctors
{
    public class DoctorIndexViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<AccountModel> CurrentUser { get; } = new BindObject<AccountModel>();
        public BindObject<SearchTypes> SearchKeyModel { get; } = new SearchTypes();
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private List<AccountModel> _userList;
        public List<AccountModel> UserList
        {
            get => _userList;
            set => SetProperty(ref _userList, value);
        }
        private int PageSize = 32;
        #endregion
        #region 定义方法
        public ICommand AddUserCommand { get; }
        public ICommand EditPatientCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand RecoverUserCommand { get; }
        public ICommand SelectedUserCommand { get; }
        public ICommand SearchCommand => new DelegateCommand(Search);
        public ICommand PageUpdatedCommand => new DelegateCommand(PageIndexChange);
        #endregion
        private readonly IDialogService _dialogService;
        private readonly IUserService _userService;
        private readonly IDictionaryService _dictionaryService;
        public DoctorIndexViewModel(IDictionaryService dictionaryService, IUserSessionService userSession, IUserService userService, IDialogService dialogService, IEventAggregator eventAggregator)
            : base(eventAggregator, userSession)
        {
            _dialogService = dialogService;
            _userService = userService;
            _dictionaryService = dictionaryService;
            AddUserCommand = new DelegateCommand(AddUser);
            DeleteUserCommand = new DelegateCommand(DeleteUser);
            RecoverUserCommand = new DelegateCommand(RecoverUser);
            SelectedUserCommand = new DelegateCommand<AccountModel>(SelectedUser);
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            //进入页面时加载数据 
            CurrentUser.Value = null;
            InitDate();
        }
        private void InitDate()
        {
            PageIndex.Value = 1;
            var total = _userService.GetUserListTotal(SearchKeyModel.Value.DoctorName);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            UserList = _userService.GetUserList(PageIndex.Value, PageSize, SearchKeyModel.Value.DoctorName);
        }
        private void Search()
        {
            InitDate();
        }
        private void PageIndexChange()
        {
            UserList = _userService.GetUserList(PageIndex.Value, PageSize, SearchKeyModel.Value.DoctorName);
        }
        private void AddUser()
        {
            _dialogService.ShowDialog(NavigateViewConfig.EditDoctorDialogView, null, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    InitDate();
                }
            }, NavigateViewConfig.DialogViewModelBase);
        }
        private void DeleteUser()
        {
            if (CurrentUser.Value == null || string.IsNullOrWhiteSpace(CurrentUser.Value.UserName))
            {
                Core.Dialogs.Dialog.Error("请选择要停用的用户");
                return;
            }
            if (Core.Dialogs.Dialog.Confirm($"确定要停用{CurrentUser.Value.UserName}?"))
            {
                CurrentUser.Value.State = 0;
                if (_userService.DeleteUser(CurrentUser.Value))
                {
                    InitDate();
                    Core.Dialogs.Dialog.Info("停用成功", $"成功停用{CurrentUser.Value.UserName}");
                    CurrentUser.Value = null;
                }
            }
        }
        private void RecoverUser()
        {
            if (CurrentUser.Value == null || string.IsNullOrWhiteSpace(CurrentUser.Value.UserName))
            {
                Core.Dialogs.Dialog.Error("请选择要恢复的用户");
                return;
            }
            if (Core.Dialogs.Dialog.Confirm($"确定要恢复{CurrentUser.Value.UserName}?"))
            {
                CurrentUser.Value.State = 1;
                if (_userService.DeleteUser(CurrentUser.Value))
                {
                    InitDate();
                    Core.Dialogs.Dialog.Info("恢复成功", $"成功恢复{CurrentUser.Value.UserName}");
                    CurrentUser.Value = null;
                }
            }
        }
        private void SelectedUser(AccountModel model)
        {
            CurrentUser.Value = model;
        }
        public class SearchTypes : BindableBase
        {
            private string _doctorName;
            public string DoctorName
            {
                get => _doctorName;
                set => SetProperty(ref _doctorName, value);
            }
        }
    }
}
