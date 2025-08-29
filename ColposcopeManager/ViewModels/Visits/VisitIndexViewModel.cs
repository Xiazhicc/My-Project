using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using Prism.Commands;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Visits
{
    public class VisitIndexViewModel : DockViewModel
    {
        #region 定义属性
        #endregion
        #region 定义方法
        #endregion
        public VisitIndexViewModel(IEventAggregator eventAggregator, IUserSessionService userSession) : base(eventAggregator, userSession)
        {
        }
    }
}
