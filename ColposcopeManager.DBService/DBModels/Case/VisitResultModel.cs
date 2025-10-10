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
        /// 检查位置
        /// </summary>
        [Column("InspectionBodyPart")]
        public string InspectionBodyPart { get; set; }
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
        /// RCI图片路径
        /// </summary>
        [Column("RCI_ImageUrl")]
        public string RCI_ImageUrl { get; set; }
        /// <summary>
        /// 边界
        /// </summary>
        [Column("RCI_BJ")]
        public string RCI_BJ { get; set; }
        /// <summary>
        /// 边界得分
        /// </summary>
        [Column("RCI_BJF")]
        public int? RCI_BJF { get; set; }
        /// <summary>
        /// 颜色
        /// </summary>
        [Column("RCI_YS")]
        public string RCI_YS { get; set; }
        /// <summary>
        /// 颜色得分
        /// </summary>
        [Column("RCI_YSF")]
        public int? RCI_YSF { get; set; }
        /// <summary>
        /// 血管
        /// </summary>
        [Column("RCI_XG")]
        public string RCI_XG { get; set; }
        /// <summary>
        /// 血管得分
        /// </summary>
        [Column("RCI_XGF")]
        public int? RCI_XGF { get; set; }
        /// <summary>
        /// 碘反应
        /// </summary>
        [Column("RCI_DFY")]
        public string RCI_DFY { get; set; }
        /// <summary>
        /// 碘反应得分
        /// </summary>
        [Column("RCI_DFYF")]
        public int? RCI_DFYF { get; set; }
        /// <summary>
        /// RCI总分
        /// </summary>
        [Column("RCI_TotalScore")]
        public int? RCI_TotalScore { get; set; }
        /// <summary>
        /// 报告模板
        /// </summary>
        [Column("ReportType")]
        public string ReportType { get; set; }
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
