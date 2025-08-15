using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Case
{
    [Table("user_info_visitresult")]
    public class VisitResultModel
    {
        public int Id { get; set; }
        /// <summary>
        /// 检查编码
        /// </summary>
        [Column("VisitNumber")]
        public string VisitNumber { get; set; }
        /// <summary>
        /// 检查项目
        /// </summary>
        [Column("InspectionItems")]
        public string InspectionItems { get; set; }
        /// <summary>
        /// 诊断结果
        /// </summary>
        [Column("Diagnosis")]
        public string Diagnosis { get; set; }
        /// <summary>
        /// 病人主述
        /// </summary>
        [Column("PatientNarration")]
        public string PatientNarration { get; set; }
        /// <summary>
        /// 病理图片Id
        /// </summary>
        [Column("ImageIds")]
        public string ImageIds { get; set; }
        /// <summary>
        /// 观察分析
        /// </summary>
        [Column("ObserveAnalysis")]
        public string ObserveAnalysis { get; set; }
        /// <summary>
        /// 图片诊断
        /// </summary>
        [Column("ImageDiagnosis")]
        public string ImageDiagnosis { get; set; }
        /// <summary>
        /// 建议
        /// </summary>
        [Column("Recommend")]
        public string Recommend { get; set; }
        /// <summary>
        /// 创建医生Id
        /// </summary>
        [Column("CreatorId")]
        public string CreatorId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("CreationTime")]
        public string CreationTime { get; set; }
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
