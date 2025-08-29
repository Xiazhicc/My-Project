using ColposcopeManager.Core.Services;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace ColposcopeManager.Core.ViewModels
{
    public class DockViewModel : BindableBase, IConfirmNavigationRequest
    {
        public Guid Id { get; set; }

        #region IsSelected
        private bool _IsSelected;
        public bool IsSelected
        {
            get { return _IsSelected; }
            set
            {
                if (_IsSelected != value)
                {
                    _IsSelected = value;
                    RaisePropertyChanged("IsSelected");
                }
            }
        }
        public virtual void SelectedChanged(bool isSelected)
        {
            IsSelected = isSelected;
        }
        #endregion

        #region IsShow
        private bool _isShow = true;
        public bool IsShow
        {
            get => _isShow;
        }
        public virtual void ShowChanged(bool isShow)
        {
            _isShow = isShow;
        }
        #endregion

        protected IEventAggregator _eventAggregator = null;
        protected readonly IUserSessionService _userSession;
        /// <summary>
        /// 订阅事件集合
        /// </summary>
        protected List<SubscriptionToken> SubscriptionTokens { get; set; }
        /// <summary>
        /// 授权信息
        /// </summary>
        public DockViewModel(IEventAggregator eventAggregator, IUserSessionService userSession)
        {
            Id = Guid.NewGuid();
            SubscriptionTokens = new List<SubscriptionToken>();
            if (_eventAggregator == null)
            {
                _eventAggregator = eventAggregator;
            }
            if (_userSession == null)
            {
                _userSession = userSession;
            }
        }


        public ICommand LoadedCommand => new DelegateCommand<UserControl>(Loaded);

        public virtual void Loaded(UserControl control)
        {

        }

        public virtual void Close()
        {
            SubscriptionTokens.ForEach(a => a.Dispose());
        }

        /// <summary>
        /// 导航进入
        /// </summary>
        /// <param name="navigationContext"></param>
        public virtual void OnNavigatedTo(NavigationContext navigationContext)
        {

        }

        public virtual bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }
        /// <summary>
        /// 导航离开
        /// </summary>
        /// <param name="navigationContext"></param>
        public virtual void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }
        /// <summary>
        /// 导航确认请求
        /// </summary>
        /// <param name="navigationContext"></param>
        /// <param name="continuationCallback"></param>
        public virtual void ConfirmNavigationRequest(NavigationContext navigationContext, Action<bool> continuationCallback)
        {
            continuationCallback(true);
        }
        public void Show()
        {

        }

        public virtual bool OnClosing()
        {
            return true;
        }


    }
}
