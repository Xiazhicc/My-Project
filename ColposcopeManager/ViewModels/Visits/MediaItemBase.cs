using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Utils;
using Prism.Mvvm;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.ViewModels.Visits
{
    public abstract class MediaItemBase : BindableBase
    {
        public Guid Id { get; private set; }
        private bool isSelected = false;
        public string Diagnosis { get; set; }

        public bool IsCopyFile { get; set; }
        public bool IsSelected
        {
            get => isSelected;
            set => SetProperty(ref isSelected, value);
        }
        private string _Name;
        public string Name
        {
            get => _Name;
            set => SetProperty(ref _Name, value);
        }
        private bool isSave = false;
        public bool IsSave
        {
            get => isSave;
            set => SetProperty(ref isSave, value);
        }
        public string FilePath { get; set; }
        public abstract MediaType MediaType { get; }
        public abstract BitmapSource PreviewImage { get; }

        public PathologyImageVM PathologyImage { get; set; }


        protected MediaItemBase()
        {
            Id = Guid.NewGuid();
        }
        protected MediaItemBase(Guid id)
        {
            Id = id;
        }
        protected string GetOriginalImagePath(string filePath)
        {
            return MediaHelper.GetOriginalImagePath(filePath);
        }
        protected string GetEditedImagePath(string filePath)
        {
            return MediaHelper.GetEditedImagePath(filePath);
        }
        protected string GetTempImagePath(string filePath)
        {
            return MediaHelper.GetTempImagePath(filePath);
        }
        public abstract Task<string> Save(string dirPath);

        //public abstract object Clone();

    }

    class MediaHelper
    {
        /// <summary>
        /// 图片原始路径 用于备份
        /// </summary>
        private static string OriginalFolderPath = Path.Combine(AppConfig.ImageSavePath, "Original");
        /// <summary>
        /// 图片正常路径 用于展示
        /// </summary>
        private static string EditedFolderPath = Path.Combine(AppConfig.ImageSavePath, "Edited");
        private static string TempFolderPath = Path.Combine(AppConfig.ImageSavePath, "Temp");
        /// <summary>
        /// 获取原始绝对路径
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string GetOriginalImagePath(string filePath)
        {
            return Path.Combine(OriginalFolderPath, filePath);
        }
        /// <summary>
        /// 获取编辑后的绝对路径
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string GetEditedImagePath(string filePath)
        {
            return Path.Combine(EditedFolderPath, filePath);
        }
        public static string GetTempImagePath(string filePath)
        {
            return Path.Combine(TempFolderPath, filePath);
        }
    }
    static class BitmapSourceExtension
    {
        public static void Save(this BitmapSource image, string filePath)
        {
            FileHelper.CreateDirectory(filePath);
            Application.Current.Dispatcher.Invoke(() =>
            {
                BitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(image));

                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                {
                    encoder.Save(fileStream);
                }
            });
        }
    }
}
