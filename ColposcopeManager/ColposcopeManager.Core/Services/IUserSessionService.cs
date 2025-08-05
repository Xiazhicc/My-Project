using ColposcopeManager.Core.Events;
using ColposcopeManager.Core.Model;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Services
{
    public interface IUserSessionService
    {
        /// <summary>
        /// 当前用户
        /// </summary>
        UserModel CurrentUser { get; set; }
    }
    public class UserSessionService : BindableBase, IUserSessionService
    {
        /// <summary>
        /// 当前用户
        /// </summary>
        public UserModel CurrentUser { get; set; }
        private readonly IEventAggregator _eventAggregator;
        public UserSessionService(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            _eventAggregator.GetEvent<LoginSuccessEvent>().Subscribe(LoginSuccess);
            _eventAggregator.GetEvent<LoginOutEvent>().Subscribe(LoginOut);
        }
        private void LoginSuccess(UserModel model)
        {
            CurrentUser = model;
        }
        private void LoginOut()
        {
            CurrentUser = null;
        }
    }
}
