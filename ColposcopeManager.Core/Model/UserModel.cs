using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Model
{
    public class UserModel
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public long Role { get; set; }
        public UserModel()
        {

        }
        public UserModel(string account, string password, long role, int id)
        {
            UserName = account;
            Password = password;
            Role = role;
            Id = id;
        }

    }
}
