using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Dictionarys
{
    [Table("user_info_dictionary")]
    public class DictionaryModel
    {
        public int Id { get; set; }
        /// <summary>
        /// 病例编码
        /// </summary>
        [Column("Name")]
        public string Name { get; set; }
        /// <summary>
        /// 上一次就诊编号
        /// </summary>
        [Column("TypeName")]
        public string TypeName { get; set; }
        /// <summary>
        /// 字典类别
        /// </summary>
        public int Type { get; set; }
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
        /// 最后修改ID
        /// </summary>
        [Column("LastModifierId")]
        public string LastModifierId { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Column("LastModificationTime")]
        public string LastModificationTime { get; set; }
        /// <summary>
        /// 账号状态：1-正常；2-已删除
        /// </summary>
        public int? State { get; set; }
    }
}
