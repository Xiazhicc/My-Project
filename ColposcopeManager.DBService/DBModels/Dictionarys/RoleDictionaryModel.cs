using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Dictionarys
{
    [Table("system_role_authority")]
    public class RoleDictionaryModel
    {
        public int Id { get; set; }
        /// <summary>
        /// 角色
        /// </summary>
        [Column("Role")]
        public int Role { get; set; }
        /// <summary>
        /// 权限Id
        /// </summary>
        [Column("DictionatyId")]
        public int DictionatyId { get; set; }
        /// <summary>
        /// 对应字段名称
        /// </summary>
        [Column("Alias")]
        public string Alias { get; set; }
        /// <summary>
        /// 创建者账号
        /// </summary>
        [Column("CreatorId")]
        public string CreatorId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("CreationTime")]
        public string CreationTime { get; set; }
        /// <summary>
        /// 修改者账号
        /// </summary>
        [Column("LastModifierId")]
        public string LastModifierId { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [Column("LastModificationTime")]
        public string LastModificationTime { get; set; }
        /// <summary>
        /// 账号状态：1-正常；2-已删除
        /// </summary>
        public int? State { get; set; }
    }
}
