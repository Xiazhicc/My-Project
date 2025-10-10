using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Utils
{
    public class BackupHelper
    {
        /// <summary>
        /// 数据库备份
        /// </summary>
        /// <returns></returns>
        public static string BackupDatabase()
        {
            try
            {
                var fileName = "backup_" + DateTime.Now.ToString("yyyy-MM-dd HHmmss") + ".db";
                string dbPath = Path.Combine(UtilsCommon.BasePath, "ColposcopeSystem.db");
                string saveFilePath = Path.Combine(AppConfig.DataBaseBackupPath, fileName);
                NLogger.Instance.Info($"开始备份数据库:{fileName}");
                UtilsCommon.CopyFile(dbPath, saveFilePath);
                if (AppConfig.IsAutoBackupDataBase)
                {
                    AppConfig.NextDataBaseBackupTime = DateTime.Now.Date.AddDays(int.Parse(AppConfig.DataBaseBackupInterval)).ToString();
                    AppConfigHelper.UpdateAppConfig("NextDataBaseBackupTime", AppConfig.NextDataBaseBackupTime);
                }
                NLogger.Instance.Info($"备份成功:{fileName}");
                return $"备份成功 文件名:\n{fileName}";
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error($"备份失败");
                return "备份失败：" + ex.Message;
            }
        }
    }
}
