using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Core.Converters
{
    public class StringToBitmapImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (string.IsNullOrEmpty((string)value))
            {
                return null;
            }
            BitmapImage bitmap = GetBitmapImageByKey((string)value);
            // 现在你可以使用这个 bitmap 变量，例如将其设置为 Image 控件的 Source
            return bitmap;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
        public BitmapImage GetBitmapImageByKey(string key)
        {
            // 尝试从全局资源字典中获取 BitmapImage
            if (Application.Current.Resources.Contains(key))
            {
                return Application.Current.Resources[key] as BitmapImage;
            }

            // 如果没有找到，则返回 null 或抛出异常
            throw new KeyNotFoundException($"Resource with key '{key}' not found.");
        }
    }
    public class StringToBitmapImageConverter2 : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (string.IsNullOrEmpty((string)value))
            {
                return null;
            }
            BitmapImage bitmap = ToBitmapImage((string)value);
            // 现在你可以使用这个 bitmap 变量，例如将其设置为 Image 控件的 Source
            return bitmap;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
        public static BitmapImage ToBitmapImage(string path)
        {
            if (path == null || path.Length == 0)
                return null;
            if (!File.Exists(path))
                return null;
            BitmapImage bitmapImage = new BitmapImage(); //初始化BitmapImage类的一个新实例
            try
            {
                string strPath = path;//图片所在的位置
                bitmapImage.BeginInit(); //表示BitmapImage初始化开始
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.UriSource = new Uri(strPath);//获取或设置BitmapImage的Uri源
                bitmapImage.EndInit();//表示BitmapImage初始化结束
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return bitmapImage;
        }
    }
}
