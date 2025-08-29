using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.ViewModels;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.ViewModels.PatientManage
{
    public class InspectPatientViewModel : DockViewModel
    {
        public InspectPatientViewModel(IUserSessionService userSession, IEventAggregator eventAggregator)
            : base(eventAggregator, userSession)
        {
        }
    }
}
