using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Model
{
    public class PrintDiagnoseModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 医院名称
        /// </summary>
        public string HospitalName { get; set; }
        public byte[] HospitalLogo { get; set; }
        public string VisitNumber { get; set; }
        /// <summary>
        /// 诊断医生
        /// </summary>
        public string DoctorName { get; set; }
        /// <summary>
        /// 检查日期
        /// </summary>
        public string VisitDate { get; set; }
        //患者性别
        public string VisitType { get; set; }
        /// <summary>
        /// 患者姓名
        /// </summary>
        public string Patient_Name { get; set; }
        //患者性别
        public string Patient_Sex { get; set; }
        //患者年龄
        public string Patient_Age { get; set; }
        //患者末次月经
        public string Patient_LastMenstrualPeriod { get; set; }
        //患者婚姻状况
        public string Patient_MaritalStatus { get; set; }
        //患者ID号
        public string Patient_Code { get; set; }
        /// <summary>
        /// 送检科室
        /// </summary>
        public string Department { get; set; }
        /// <summary>
        /// 检查部位
        /// </summary>
        public string InspectionBodyPart { get; set; }
        /// <summary>
        /// 患者主诉
        /// </summary>
        public string PatientNarration { get; set; }
        /// <summary>
        /// 拟珍结果
        /// </summary>
        public string Diagnosis { get; set; }
        /// <summary>
        /// 阴道镜所见
        /// </summary>
        public string PI_ObserveAnalysis { get; set; }
        /// <summary>
        /// 建议
        /// </summary>
        public string PI_Suggestion { get; set; }

        public byte[] VisitImage1 { get; set; }
        public byte[] VisitImage2 { get; set; }
        public byte[] VisitImage3 { get; set; }
        public byte[] VisitImage4 { get; set; }
        public byte[] RCIImage1 { get; set; }
        public byte[] RCIImage2 { get; set; }
        public string RCI_BJ { get; set; }
        public string RCI_YS { get; set; }
        public string RCI_XG { get; set; }
        public string RCI_DFY { get; set; }
        public string RCI_BJF { get; set; }
        public string RCI_YSF { get; set; }
        public string RCI_XGF { get; set; }
        public string RCI_DFYF { get; set; }
        public string RCI_TotalScore { get; set; }

        public PrintDiagnoseModel()
        {
            Title = "检查报告";
        }
    }
}
