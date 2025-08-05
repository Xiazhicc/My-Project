using ColposcopeManager.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Events
{
    public class UserChangedEventArgs : EventArgs
    {
        public UserModel NewUser { get; }
        public UserModel OldUser { get; }

        public UserChangedEventArgs(UserModel newUser, UserModel oldUser)
        {
            NewUser = newUser;
            OldUser = oldUser;
        }
    }
}
