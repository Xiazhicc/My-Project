using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Systems
{
    [Table("system_menus")]
    public class SystemMenuModel
    {
        public long? Id { get; set; }
        /// <summary>
        /// 菜单编码
        /// </summary>
        [Column("MenuCode")]
        public string MenuCode { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        [Column("MenuName")]
        public string MenuName { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        [Column("IconUrl")]
        public string IconUrl { get; set; }
        /// <summary>
        /// 角色：1-管理员；2-医生
        /// </summary>
        [Column("MenuView")]
        public string MenuView { get; set; }
        /// <summary>
        /// 创建者账号
        /// </summary>
        [Column("ParentCode")]
        public string ParentCode { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("Sort")]
        public long Sort { get; set; }
        /// <summary>
        /// 账号状态：1-正常；2-已删除
        /// </summary>
        [Column("State")]
        public long State { get; set; }
    }
}
