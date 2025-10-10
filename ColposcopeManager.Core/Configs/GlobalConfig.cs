using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAXColposcopeManager.Core.Config
{
    /// <summary>
    /// 全局配置
    /// </summary>
    public class GlobalConfig
    {
        /// <summary>
        /// 数据库名
        /// </summary>
        public const string DbName = "db.db";
        /// <summary>
        /// 网页数据缓存
        /// </summary>
        public static string WebCache = Path.Combine(AppDirectory, "webCache");
        /// <summary>
        /// app启动路径
        /// </summary>
        public static string AppDirectory
        {
            get
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

    }
}
