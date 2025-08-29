using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Authoritys
{
    [Table("user_info_authority")]
    public class UserAuthorityModel
    {
        public int Id { get; set; }
        /// <summary>
        /// 用户账号
        /// </summary>
        [Column("UserId")]
        public string UserId { get; set; }
        /// <summary>
        /// 权限Id
        /// </summary>
        [Column("DictionatyId")]
        public int DictionatyId { get; set; }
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
