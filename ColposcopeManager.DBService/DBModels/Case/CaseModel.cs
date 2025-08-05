using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Case
{
    [Table("user_info_cases")]
    public class CaseModel
    {
        public int Id { get; set; }
        /// <summary>
        /// 病例编码
        /// </summary>
        [Column("VisitNumber")]
        public string VisitNumber { get; set; }
        /// <summary>
        /// 上一次就诊编号
        /// </summary>
        [Column("PreviousNumber")]
        public string PreviousNumber { get; set; }
        /// <summary>
        /// 主病例编码
        /// </summary>
        [Column("CaseNumber")]
        public string CaseNumber { get; set; }
        /// <summary>
        /// 类型：1:初诊；2-复诊
        /// </summary>
        [Column("VisitType")]
        public int? VisitType { get; set; }
        /// <summary>
        /// 检查日期
        /// </summary>
        [Column("VisitDate")]
        public string VisitDate { get; set; }
        /// <summary>
        /// 患者标识码
        /// </summary>
        [Column("PatientNumber")]
        public string PatientNumber { get; set; }
        /// <summary>
        /// 患者年龄
        /// </summary>
        [Column("Age")]
        public string Age { get; set; }
        /// <summary>
        /// 末次月经
        /// </summary>
        [Column("LastMenstrualPeriod")]
        public string LastMenstrualPeriod { get; set; }
        /// <summary>
        /// HCG
        /// </summary>
        [Column("HCG")]
        public string HCG { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        [Column("MaritalStatus")]
        public string MaritalStatus { get; set; }
        /// <summary>
        /// 避孕方式
        /// </summary>
        [Column("ContraceptionMethod")]
        public string ContraceptionMethod { get; set; }
        /// <summary>
        /// 孕次
        /// </summary>
        [Column("Gravidity")]
        public string Gravidity { get; set; }
        /// <summary>
        /// 产次
        /// </summary>
        [Column("Parity")]
        public string Parity { get; set; }
        /// <summary>
        /// 流产次数
        /// </summary>
        [Column("MiscarriageNumber")]
        public string MiscarriageNumber { get; set; }
        /// <summary>
        /// 性伙伴数
        /// </summary>
        [Column("SexualPartnerNumber")]
        public string SexualPartnerNumber { get; set; }
        /// <summary>
        /// 吸烟史
        /// </summary>
        [Column("SmokingHistory")]
        public string SmokingHistory { get; set; }
        /// <summary>
        /// 创建医生Id
        /// </summary>
        [Column("DoctorId")]
        public string DoctorId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("CreationTime")]
        public string CreationTime { get; set; }
        /// <summary>
        /// 拟诊
        /// </summary>
        [Column("Diagnosis")]
        public string Diagnosis { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Column("Remarks")]
        public string Remarks { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Column("LastModificationTime")]
        public string LastModificationTime { get; set; }
        /// <summary>
        /// 最后修改ID
        /// </summary>
        [Column("LastModifierId")]
        public string LastModifierId { get; set; }
        /// <summary>
        /// 账号状态：1-正常；2-已删除
        /// </summary>
        public int? State { get; set; }
    }
}
