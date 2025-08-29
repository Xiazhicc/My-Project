using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Authoritys
{
    public class UserAuthorityViewModel : UserAuthorityModel
    {
        public string UserName { get; set; }
        public int Role { get; set; }
        public string Name { get; set; }
        public int value1 { get; set; }
        public int value2 { get; set; }
        public int value3 { get; set; }
        public int value4 { get; set; }
        public int value5 { get; set; }
        public int value6 { get; set; }
        public int value7 { get; set; }
        public int value8 { get; set; }
        public int value9 { get; set; }
        public int AddUserAuthority { get; set; }
        public int DeleteUserAuthority { get; set; }
        public int AddPatientAuthority { get; set; }
        public int EditPatientAuthority { get; set; }
        public int DeletePatientAuthority { get; set; }
        public int AddCaseAuthority { get; set; }
        public int EditCaseAuthority { get; set; }
        public int DeleteCaseAuthority { get; set; }
        public int AddTermAuthority { get; set; }
        public int EditTermAuthority { get; set; }
        public int DeleteTermAuthority { get; set; }
    }
}
