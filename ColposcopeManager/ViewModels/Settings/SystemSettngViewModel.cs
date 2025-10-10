using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using FolderBrowserEx;
using Prism.Commands;
using Prism.Events;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Settings
{
    public class SystemSettngViewModel : DockViewModel
    {
        #region 定义属性
        private string _HospitalName;
        /// <summary>
        /// 保存图片到本地路径
        /// </summary>
        public string HospitalName
        {
            get => _HospitalName;
            set => SetProperty(ref _HospitalName, value, UpdateAppConfig);
        }
        private string _ImageSavePath;
        /// <summary>
        /// 保存图片到本地路径
        /// </summary>
        public string ImageSavePath
        {
            get => _ImageSavePath;
            set => SetProperty(ref _ImageSavePath, value, UpdateAppConfig);
        }
        private string _ImageBackupPath;
        /// <summary>
        /// 保存图片到本地路径
        /// </summary>
        public string ImageBackupPath
        {
            get => _ImageBackupPath;
            set => SetProperty(ref _ImageBackupPath, value, UpdateAppConfig);
        }
        private bool _IsSaveOriginalImage;
        /// <summary>
        /// 是否保存原始图片
        /// </summary>
        public bool IsSaveOriginalImage
        {
            get => _IsSaveOriginalImage;
            set => SetProperty(ref _IsSaveOriginalImage, value, UpdateAppConfig);
        }
        private bool _IsAutoClearTempFiles;
        public bool IsAutoClearTempFiles
        {
            get => _IsAutoClearTempFiles;
            set => SetProperty(ref _IsAutoClearTempFiles, value, UpdateAppConfig);
        }
        private bool _IsAutoBackupDataBase;
        /// <summary>
        /// 是否自动备份数据库
        /// </summary>
        public bool IsAutoBackupDataBase
        {
            get => _IsAutoBackupDataBase;
            set => SetProperty(ref _IsAutoBackupDataBase, value, UpdateAppConfig2);
        }
        private string _ImageBackupMsg;
        /// <summary>
        /// 备份提示
        /// </summary>
        public string ImageBackupMsg
        {
            get => _ImageBackupMsg;
            set => SetProperty(ref _ImageBackupMsg, value);
        }
        private string _DataBaseBackupPath;
        /// <summary>
        /// 数据库备份路径
        /// </summary>
        public string DataBaseBackupPath
        {
            get => _DataBaseBackupPath;
            set => SetProperty(ref _DataBaseBackupPath, value, UpdateAppConfig);
        }
        private string _DataBaseBackupMsg;
        /// <summary>
        /// 备份提示
        /// </summary>
        public string DataBaseBackupMsg
        {
            get => _DataBaseBackupMsg;
            set => SetProperty(ref _DataBaseBackupMsg, value);
        }
        private string _DataBaseBackupInterval;
        public string DataBaseBackupInterval
        {
            get => _DataBaseBackupInterval;
            set => SetProperty(ref _DataBaseBackupInterval, value, UpdateAppConfig2);
        }
        #endregion
        #region 定义方法
        public ICommand SelectFolderCommand => new DelegateCommand<string>(SelectFolder);
        public ICommand BackupImagesCommand => new DelegateCommand<string>(SelectFolder);
        public ICommand BackupDatabaseCommand => new DelegateCommand(BackupDatabase);
        #endregion
        private readonly IDialogService _dialogService;
        public SystemSettngViewModel(IEventAggregator eventAggregator, IUserSessionService userSession) : base(eventAggregator, userSession)
        {
            InitConfig();
        }
        private void InitConfig()
        {
            UtilsCommon.CreateDir(AppConfig.ImageBackupPath);
            UtilsCommon.CreateDir(AppConfig.DataBaseBackupPath);
            _HospitalName = AppConfig.HospitalName;
            _ImageBackupPath = AppConfig.ImageBackupPath;
            _IsAutoClearTempFiles = AppConfig.IsAutoClearTempFiles;
            _IsSaveOriginalImage = AppConfig.IsSaveOriginalImage;
            _IsAutoBackupDataBase = AppConfig.IsAutoBackupDataBase;
            _DataBaseBackupPath = AppConfig.DataBaseBackupPath;
            _DataBaseBackupInterval = AppConfig.DataBaseBackupInterval + "天";
        }
        private void UpdateAppConfig()
        {
            AppConfig.HospitalName = HospitalName;
            AppConfig.ImageBackupPath = ImageBackupPath;
            AppConfig.IsAutoClearTempFiles = IsAutoClearTempFiles;
            AppConfig.IsSaveOriginalImage = IsSaveOriginalImage;
            AppConfig.DataBaseBackupPath = DataBaseBackupPath;
            AppConfig.DataBaseBackupInterval = "" + int.Parse(DataBaseBackupInterval.Replace("天", ""));
            AppConfigHelper.UpdateAppConfig(typeof(AppConfig));
        }
        private void UpdateAppConfig2()
        {
            AppConfig.IsAutoBackupDataBase = IsAutoBackupDataBase;
            if (AppConfig.IsAutoBackupDataBase)
            {
                if (string.IsNullOrWhiteSpace(_DataBaseBackupInterval))
                {
                    AppConfig.DataBaseBackupInterval = "7";
                    DataBaseBackupInterval = AppConfig.DataBaseBackupInterval + "天";
                }
                else
                {
                    AppConfig.DataBaseBackupInterval = "" + int.Parse(DataBaseBackupInterval.Replace("天", ""));
                }
                AppConfig.NextDataBaseBackupTime = DateTime.Now.Date.AddDays(int.Parse(AppConfig.DataBaseBackupInterval)).ToString();
                AppConfigHelper.UpdateAppConfig(typeof(AppConfig));
            }
        }
        private void SelectFolder(string propertyName)
        {
            //选择导出目录
            //FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            FolderBrowserDialog folderBrowser = new FolderBrowserDialog();
            folderBrowser.AllowMultiSelect = false;
            folderBrowser.Title = "选择目录";
            if (folderBrowser.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.GetType().GetProperty(propertyName).SetValue(this, folderBrowser.SelectedFolder);
            }
            NLogger.Instance.Debug($"选择{propertyName}目录:{folderBrowser.SelectedFolder}");
        }
        private void BackupDatabase()
        {
            DataBaseBackupMsg = BackupHelper.BackupDatabase();
        }
    }
}
