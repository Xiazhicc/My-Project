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
        /// 诊断医生
        /// </summary>
        public string Doctor { get; set; }
        /// <summary>
        /// 检查日期
        /// </summary>
        public DateTime InspectionDate { get; set; }
        /// <summary>
        /// 患者姓名
        /// </summary>
        public string Patient_Name { get; set; }
        //患者性别
        public string Patient_Sex { get; set; }
        //患者年龄
        public string Patient_Age { get; set; }
        //患者ID号
        public string Patient_Code { get; set; }
        /// <summary>
        /// 送检科室
        /// </summary>
        public string Department { get; set; }
        /// <summary>
        /// 检查部位
        /// </summary>
        public string Inspection_BodyPart { get; set; }
        /// <summary>
        /// 诊断
        /// </summary>
        public string Diagnosis { get; set; }
        /// <summary>
        /// 分析
        /// </summary>
        public string PI_Analysis { get; set; }
        /// <summary>
        /// 病理图像 诊断
        /// </summary>
        public string PI_Diagnosis { get; set; }
        /// <summary>
        /// 建议
        /// </summary>
        public string PI_Suggestion { get; set; }

        public byte[] Image1 { get; set; }
        public string Image1_Name { get; set; }
        public byte[] Image2 { get; set; }
        public string Image2_Name { get; set; }
        public byte[] Image3 { get; set; }
        public string Image3_Name { get; set; }
        public byte[] Image4 { get; set; }
        public string Image4_Name { get; set; }

        public PrintDiagnoseModel()
        {
            Title = "检查报告";
        }
    }
}
