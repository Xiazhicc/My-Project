using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Core.Utils
{
    public class UtilsCommon
    {
        public static string BasePath = AppDomain.CurrentDomain.BaseDirectory;
        public static string GenerateRandomCode(int count)
        {
            Random random = new Random();
            var sb = new StringBuilder();
            // 前5位数字
            for (int i = 0; i < count - 1; i++)
            {
                sb.Append(random.Next(0, 10)); // 0-9
            }
            // 最后一位数字或大写字母
            int lastCharType = random.Next(0, 2); // 0=数字，1=字母
            if (lastCharType == 0)
            {
                sb.Append(random.Next(0, 10)); // 数字
            }
            else
            {
                sb.Append((char)random.Next(65, 91)); // A-Z
            }
            return sb.ToString();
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
