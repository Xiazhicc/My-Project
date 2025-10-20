using ColposcopeManager.Camera;
using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.ViewModels.Visits
{
    public class ImageItem : MediaItemBase
    {
        /// <summary>

        public BitmapSource OriginalImage { get; }
        private BitmapSource _EditedImage;


        /// <summary>
        /// 该图片拍摄的分辨率
        /// </summary>
        public VideoResolution videoResolution;
        /// <summary>
        /// 该图片拍摄的放大倍数
        /// </summary>
        public double magnification;
        public BitmapSource EditedImage
        {
            get => _EditedImage;
            set => SetProperty(ref _EditedImage, value, nameof(PreviewImage));
        }

        public override BitmapSource PreviewImage => EditedImage;

        public override MediaType MediaType => MediaType.PNG;

        /// <summary>
        /// 拍照图片放大倍数和分辨率
        /// </summary>
        /// <param name="bitmapImage"></param>
        /// <param name="videoCharacteristics"></param>
        /// <param name="magnification"></param>
        public ImageItem(BitmapSource bitmapImage, VideoResolution videoResolution, double magnification)
        {
            this.videoResolution = videoResolution;
            this.magnification = magnification;
            if (null != bitmapImage)
            {
                OriginalImage = bitmapImage;
                EditedImage = bitmapImage.Clone();
            }
            PathologyImage = new PathologyImageVM
            {
                Id = Id,
                DateToken = DateTime.Now,
                MediaType = MediaType.PNG,
            };
            string filePath = Path.Combine($"{DateTime.Now:yyyyMMddHHmmss}.png");
            filePath = GetTempImagePath(filePath);
            bitmapImage.Save(filePath);
            FilePath = filePath;
        }
        public ImageItem(string filePath)
        {
            OriginalImage = UtilsCommon.ToBitmapImage(AppConfig.ImageSavePath + filePath);
            EditedImage = OriginalImage.Clone();
            FilePath = AppConfig.ImageSavePath + filePath;
            IsSave = true;
        }
        /// <summary>
        /// 保存图片到本地
        /// </summary>
        /// <param name="dirPath">相对目录</param>
        /// <returns></returns>
        public override async Task<string> Save(string dirPath)
        {
            string filePath = $"{dirPath}{DateTime.Now:yyyyMM}/{DateTime.Now:yyyyMMddHHmmss}.png";

            string o = base.GetOriginalImagePath(filePath);
            string e = base.GetEditedImagePath(filePath);

            await SaveImage(OriginalImage, o);
            await SaveImage(EditedImage, e);

            return filePath;
        }



        public static async Task SaveImage(BitmapSource image, string filePath)
        {
            await Task.Run(() =>
            {
                try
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
                catch (Exception ex)
                {
                    NLogger.Instance.Error(ex);
                }
            });
        }
    }
}
