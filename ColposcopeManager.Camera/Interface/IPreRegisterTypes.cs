using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Camera.Interface
{
    public interface IPreRegisterTypes
    {
        void RegisterTypes(IContainerRegistry containerRegistry);
    }
}
