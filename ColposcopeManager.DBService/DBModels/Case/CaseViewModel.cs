using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Case
{
    public class CaseViewModel : CaseModel
    {
        public string InspectionBodyPart { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        /// <summary>
        /// 检测结果
        /// </summary>
        public string Diagnosis {  get; set; }
    }
}
