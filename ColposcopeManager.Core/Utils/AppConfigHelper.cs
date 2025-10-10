using ColposcopeManager.Core.Configs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static ImTools.ImMap;

namespace ColposcopeManager.Core.Utils
{
    public class AppConfigHelper
    {
        public static string exeConfigPath = Assembly.GetEntryAssembly()?.Location ?? "";

        public static void InitAppConfig()
        {
            SetAppConfig(typeof(AppConfig));
            if (string.IsNullOrWhiteSpace(AppConfig.HospitalName))
            {
                AppConfig.HospitalName = "某某某医院";
                UpdateAppConfig("HospitalName", AppConfig.HospitalName);
            }
            if (string.IsNullOrWhiteSpace(AppConfig.ImageSavePath))
            {
                AppConfig.ImageSavePath = Path.Combine(UtilsCommon.BasePath, "Resources/ReportImages/");
                UpdateAppConfig("ImageSavePath", AppConfig.ImageSavePath);
            }
            if (string.IsNullOrWhiteSpace(AppConfig.ImageBackupPath))
            {
                AppConfig.ImageBackupPath = Path.Combine(GetAppDocumentsFolder(), "Datas");
                UpdateAppConfig("ImageBackupPath", AppConfig.ImageBackupPath);
            }
            if (string.IsNullOrWhiteSpace(AppConfig.DataBaseBackupPath))
            {
                AppConfig.DataBaseBackupPath = Path.Combine(GetAppDocumentsFolder(), "Files");
                UpdateAppConfig("DataBaseBackupPath", AppConfig.DataBaseBackupPath);
            }
            if (string.IsNullOrWhiteSpace(AppConfig.Print_Diagnose_Template))
            {
                AppConfig.Print_Diagnose_Template = Path.Combine(UtilsCommon.BasePath, "Resources/PrintTemplates", "Diagnose.frx");
                UpdateAppConfig("Print_Diagnose_Template", AppConfig.Print_Diagnose_Template);
            }
            if (AppConfig.IsAutoBackupDataBase)
            {
                if (string.IsNullOrWhiteSpace(AppConfig.NextDataBaseBackupTime))
                {
                    AppConfig.NextDataBaseBackupTime = DateTime.Now.Date.AddDays(int.Parse(AppConfig.DataBaseBackupInterval)).ToString();
                    UpdateAppConfig("NextDataBaseBackupTime", AppConfig.NextDataBaseBackupTime);
                }
                else if (DateTime.Compare(DateTime.Now.Date, DateTime.Parse(AppConfig.NextDataBaseBackupTime)) >= 0)
                {
                    BackupHelper.BackupDatabase();
                }
            }
        }

        /// <summary>
        /// 获取应用程序特定的文档子文件夹
        /// </summary>
        public static string GetAppDocumentsFolder(string appFolderName = null)
        {
            string documentsPath = GetUserDocumentsPath();

            // 如果没有指定文件夹名，使用应用程序名称
            if (string.IsNullOrEmpty(appFolderName))
            {
                appFolderName = GetApplicationName();
            }

            string appFolderPath = Path.Combine(documentsPath, appFolderName);

            return appFolderPath;
        }
        /// <summary>
        /// 获取当前用户的文档目录路径
        /// </summary>
        public static string GetUserDocumentsPath()
        {
            // 方法1：使用Environment.GetFolderPath（推荐）
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return documentsPath;
        }

        private static string GetApplicationName()
        {
            // 获取应用程序名称
            return AppDomain.CurrentDomain.FriendlyName
                .Replace(".exe", "")
                .Replace(".dll", "");
        }
        public static string GetConnectionString(string name)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(exeConfigPath);
            string connection = config.ConnectionStrings.ConnectionStrings[name].ConnectionString ?? "";
            //string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            return connection;
        }
        ///<summary> 
        ///返回*.exe.config文件中appSettings配置节的value项 
        ///</summary> 
        ///<param name="strKey"></param> 
        ///<returns></returns> 
        public static TValue GetAppConfig<TValue>(string strKey, TValue def = default)
        {
            try
            {
                var value = GetAppConfig(strKey);
                return MyConvert.To<TValue>(value);
            }
            catch (Exception ex)
            {
                return def;
            }
        }
        ///<summary> 
        ///返回*.exe.config文件中appSettings配置节的value项 
        ///</summary> 
        ///<param name="strKey"></param> 
        ///<returns></returns> 
        public static string GetAppConfig(string strKey)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(exeConfigPath);
            foreach (string key in config.AppSettings.Settings.AllKeys)
            {
                if (key == strKey)
                {
                    return config.AppSettings.Settings[strKey].Value.ToString();
                }
            }
            return null;
        }
        public static List<KeyValue> GetAppSettings()
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(exeConfigPath);
            List<KeyValue> settings = new List<KeyValue>();
            foreach (string key in config.AppSettings.Settings.AllKeys)
            {
                settings.Add(new KeyValue(key, config.AppSettings.Settings[key].Value));

            }
            return settings;
        }

        ///<summary> 
        ///在*.exe.config文件中appSettings配置节增加一对键值对 
        ///</summary> 
        ///<param name="newKey"></param> 
        ///<param name="newValue"></param> 
        public static void UpdateAppConfig(string newKey, string newValue)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(exeConfigPath);
            bool exist = false;
            foreach (string key in config.AppSettings.Settings.AllKeys)
            {
                if (key == newKey)
                {
                    exist = true;
                }
            }
            if (exist)
            {
                config.AppSettings.Settings.Remove(newKey);
            }
            config.AppSettings.Settings.Add(newKey, newValue);
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        /// <summary>
        /// 静态类型写入配置文件信息
        /// 名称相同
        /// </summary>
        /// <param name="appType"></param>
        public static void SetAppConfig(Type appType)
        {
            PropertyInfo[] props = appType.GetProperties(BindingFlags.Static | BindingFlags.Public);
            var settings = GetAppSettings();
            foreach (var item in settings)
            {
                try
                {
                    var prop = props.FirstOrDefault(a => a.Name.ToLower() == item.Key.ToLower());
                    if (prop != null)
                    {
                        object value = MyConvert.To(prop.PropertyType, item.Value);
                        prop.SetValue(null, value);
                    }
                }
                finally
                {

                }

            }
        }

        /// <summary>
        /// 静态配置文件信息写入到配置文件中
        /// 只写入配置文件中存在的配置项中
        /// </summary>
        /// <param name="appType"></param>
        public static void UpdateAppConfig(Type appType)
        {
            PropertyInfo[] props = appType.GetProperties(BindingFlags.Static | BindingFlags.Public);
            var settings = GetAppSettings();
            foreach (var item in settings)
            {
                try
                {
                    var prop = props.FirstOrDefault(a => a.Name.ToLower() == item.Key.ToLower());
                    if (prop != null)
                    {
                        object value = prop.GetValue(null);
                        if (value?.ToString().ToLower() == item.Value.ToLower())
                        {
                            continue;
                        }
                        UpdateAppConfig(item.Key, value?.ToString());
                    }
                }
                finally
                {

                }

            }
        }

    }
}
