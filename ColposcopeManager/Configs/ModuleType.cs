using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Configs
{
    public enum ModuleType
    {
        IndexView,
        CaseReportView,
    }
    public enum DataType
    {
        /// <summary>
        /// 检查项目
        /// </summary>
        JCXM = 1,
    }
    public enum AuthorityType
    {
        AddUserAuthority,
        EditUserAuthority,
        DeleteUserAuthority,
        AddPatientAuthority,
        EditPatientAuthority,
        DeletePatientAuthority,
        AddCaseAuthority,
        EditCaseAuthority,
        DeleteCaseAuthority,
        AddTermAuthority,
        EditTermAuthority,
        DeleteTermAuthority,
    }
}
