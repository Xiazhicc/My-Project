using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Events
{
    public class LoginSuccessEvent : PubSubEvent<Model.UserModel>
    {
    }
}
