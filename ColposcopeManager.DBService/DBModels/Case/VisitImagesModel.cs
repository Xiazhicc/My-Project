using DBBaseLibrary.MappingUtils;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Case
{
    [Table("user_info_visitimages")]
    public class VisitImagesModel : BindableBase
    {
        [Column("Id")]
        public int Id { get; set; }
        [Column("Name")]
        public string Name { get; set; }
        /// <summary>
        /// 检查编码
        /// </summary>
        [Column("VisitNumber")]
        public string VisitNumber { get; set; }
        /// <summary>
        /// 图片路径
        /// </summary>
        [Column("ImageUrl")]
        public string ImageUrl { get; set; }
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
        [Column("FileType")]
        public string FileType { get; set; }
    }
}
