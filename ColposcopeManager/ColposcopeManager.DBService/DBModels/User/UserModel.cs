using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.User
{
    [Table("user_info_accounts")]
    public class UserModel
    {
        public int? Id { get; set; }
        /// <summary>
        /// 用户账号
        /// </summary>
        [Column("UserName")]
        public string UserName { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        [Column("Password")]
        public string Password { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        [Column("Name")]
        public string Name { get; set; }
        /// <summary>
        /// 角色：1-管理员；2-医生
        /// </summary>
        [Column("Role")]
        public long Role { get; set; }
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
        /// 删除者账号
        /// </summary>
        [Column("DeleterId")]
        public string DeleterId { get; set; }
        /// <summary>
        /// 删除时间
        /// </summary>
        [Column("DeleteTime")]
        public string DeleteTime { get; set; }
        /// <summary>
        /// 账号状态：1-正常；2-已删除
        /// </summary>
        public int? State { get; set; }

        [Column("Gender")]
        public string Gender { get; set; }
    }
}
