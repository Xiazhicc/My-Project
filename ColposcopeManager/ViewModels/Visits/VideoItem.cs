using ColposcopeManager.Camera.Utils;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.ViewModels.Visits
{
    internal class VideoItem : MediaItemBase
    {
        private BitmapSource _image;
        public override BitmapSource PreviewImage { get => _image; }

        public override MediaType MediaType => MediaType.MP4;
     
        public VideoItem(string filePath)
        {
            FilePath = filePath;

            PathologyImage = new PathologyImageVM
            {
                Id = Id,
                DateToken = DateTime.Now,
                MediaType = MediaType.MP4,
            };
            //从视频内读取图片作为软件列表展示
            ReadPrivateImage();
        }
        private void ReadPrivateImage()
        {
            _image = VideoHelper.ReadVideoFrameToBitmapSource(FilePath, 1);
            //_image = ImageConverterHelper.ConvertBytesToBitmapImage(imgBytes);
        }

        public override async Task<string> Save(string dirPath)
        {
            string filePath = Path.Combine(
                    $"{dirPath}",
                    $"{DateTime.Now:yyyy-MM-dd}",
                    $"{PathologyImage.Id}.mp4"
                );
            string e = base.GetEditedImagePath(filePath);
            FileHelper.CreateDirectory(filePath);
            await Task.Run(() =>
            {
                File.Move(base.FilePath, e);
            });

            return filePath;
        }
    }
}
