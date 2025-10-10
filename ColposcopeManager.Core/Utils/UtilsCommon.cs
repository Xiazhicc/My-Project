using ColposcopeManager.Core.Logger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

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
        public static byte[] ConvertBitmapImageToBytes(string path)
        {
            if (path == null || path.Length == 0)
                return null;
            if (!File.Exists(path))
                return null;
            BitmapImage bitmapSource = new BitmapImage(); //初始化BitmapImage类的一个新实例
            try
            {
                string strPath = path;//图片所在的位置
                bitmapSource.BeginInit(); //表示BitmapImage初始化开始
                bitmapSource.CacheOption = BitmapCacheOption.OnLoad;
                bitmapSource.UriSource = new Uri(strPath);//获取或设置BitmapImage的Uri源
                bitmapSource.EndInit();//表示BitmapImage初始化结束
                using (MemoryStream memory = new MemoryStream())
                {
                    BitmapEncoder encoder = new BmpBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
                    encoder.Save(memory);

                    return memory.ToArray();//返回字节数组
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public static byte[] ConvertBitmapImageToBytes(BitmapSource bitmapSource)
        {
            if (bitmapSource == null)
            {
                return null;
            }
            using (MemoryStream memory = new MemoryStream())
            {
                BitmapEncoder encoder = new BmpBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
                encoder.Save(memory);

                return memory.ToArray();//返回字节数组
            }
        }
        //在当前路径下创建路径
        public static void CreateDir(string dir)
        {
            if (!Directory.Exists(dir))
            {
                // Create the directory it does not exist.
                Directory.CreateDirectory(dir);
            }
        }
        //删除存在的文件
        public static void DeleteFile(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    File.Delete(path);
                }
                catch (Exception ex)
                {
                    NLogger.Instance.Error("删除文件失败" + ex.Message);
                }
            }
        }
        /// <summary>
        /// 删除指定路径下所有文件和文件夹
        /// </summary>
        /// <param name="srcPath"></param>
        public static void DelectDir(string srcPath)
        {
            try
            {
                if (Directory.Exists(srcPath))
                {
                    DirectoryInfo dir = new DirectoryInfo(srcPath);
                    FileSystemInfo[] fileinfo = dir.GetFileSystemInfos();  //返回目录中所有文件和子目录
                    foreach (FileSystemInfo i in fileinfo)
                    {
                        if (i is DirectoryInfo)            //判断是否文件夹
                        {
                            DirectoryInfo subdir = new DirectoryInfo(i.FullName);
                            subdir.Delete(true);          //删除子目录和文件
                        }
                        else
                        {
                            File.Delete(i.FullName);      //删除指定文件
                        }
                    }
                    Directory.Delete(dir.FullName, true); //删除目录
                }
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error("删除文件夹失败" + ex.Message);
            }
        }
        public static void CopyFile(string sourceFilePath, string SaveFilePath)
        {
            try
            {
                //如果指定的存储路径不存在，则创建该存储路径
                if (!File.Exists(sourceFilePath))
                {
                    return;
                }
                File.Copy(sourceFilePath, SaveFilePath, true);
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error("复制失败" + ex.Message);
            }
        }
        public static void CopyDirectory(string sourceDirPath, string SaveDirPath)
        {
            try
            {
                //如果指定的存储路径不存在，则创建该存储路径
                if (!Directory.Exists(SaveDirPath))
                {
                    //创建
                    Directory.CreateDirectory(SaveDirPath);
                }
                //获取源路径文件的名称
                string[] files = Directory.GetFiles(sourceDirPath);
                //遍历子文件夹的所有文件
                foreach (string file in files)
                {
                    string pFilePath = SaveDirPath + "\\" + System.IO.Path.GetFileName(file);
                    if (!File.Exists(file))
                        continue;
                    File.Copy(file, pFilePath, true);
                }
                string[] dirs = Directory.GetDirectories(sourceDirPath);
                //递归，遍历文件夹
                foreach (string dir in dirs)
                {
                    CopyDirectory(dir, SaveDirPath + "\\" + System.IO.Path.GetFileName(dir));
                }
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error("复制失败" + ex.Message);
            }
        }
        public static string GetMD5HashFromFile(string fileName)
        {
            try
            {
                if (File.Exists(fileName))
                {
                    FileStream file = new FileStream(fileName, FileMode.Open);
                    System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
                    byte[] retVal = md5.ComputeHash(file);
                    file.Close();

                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < retVal.Length; i++)
                    {
                        sb.Append(retVal[i].ToString("x2"));
                    }
                    return sb.ToString();
                }
                return "";
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error("获取文件MD5失败" + ex.Message);
                return "";
            }

        }
        public static string GetMD5HashFromStream(byte[] bytes)
        {
            try
            {
                if (bytes != null && bytes.Length > 0)
                {
                    //FileStream file = new FileStream(fileName, FileMode.Open);
                    System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
                    byte[] retVal = md5.ComputeHash(bytes);
                    //file.Close();

                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < retVal.Length; i++)
                    {
                        sb.Append(retVal[i].ToString("x2"));
                    }
                    return sb.ToString();
                }
                return "";
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error("获取文件MD5失败" + ex.Message);
                return "";
            }

        }
        public static BitmapSource RenderControlToBitmap(FrameworkElement element, double scale = 1.0)
        {
            if (element == null || element.ActualWidth == 0 || element.ActualHeight == 0)
                return null;

            try
            {
                // 确保控件已经完成布局和渲染
                element.UpdateLayout();
                element.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Render);

                // 计算缩放后的尺寸
                int renderWidth = (int)(element.ActualWidth * scale);
                int renderHeight = (int)(element.ActualHeight * scale);

                if (renderWidth <= 0 || renderHeight <= 0)
                    return null;

                // 创建RenderTargetBitmap
                var renderTargetBitmap = new RenderTargetBitmap(
                    renderWidth, renderHeight,
                    96 * scale, 96 * scale,
                    PixelFormats.Pbgra32);

                // 创建绘制视觉对象
                var drawingVisual = new DrawingVisual();
                using (var drawingContext = drawingVisual.RenderOpen())
                {
                    // 创建视觉刷子
                    var visualBrush = new VisualBrush(element);

                    // 绘制控件内容
                    drawingContext.DrawRectangle(visualBrush, null,
                        new Rect(new Point(0, 0), new Point(renderWidth, renderHeight)));
                }

                // 渲染到位图
                renderTargetBitmap.Render(drawingVisual);

                return renderTargetBitmap;
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error($"渲染控件失败: {ex.Message}");
                return null;
            }
        }
        public static bool SaveControlToImage(FrameworkElement element, string filePath, BitmapEncoder encoder = null)
        {
            try
            {
                if (element == null || string.IsNullOrEmpty(filePath) || !element.IsVisible||!element.IsLoaded)
                    return false;
                element.UpdateLayout();
                // 强制更新布局
                double actualWidth = element.ActualWidth;
                double actualHeight = element.ActualHeight;
                //element.Measure(new Size(actualWidth, actualHeight));
                //element.Arrange(new Rect(element.DesiredSize));
                // 获取实际尺寸（包括Margin和Padding）
                // 添加边距确保完整捕获
                int margin = 1;
                int renderWidth = (int)actualWidth + margin * 2;
                int renderHeight = (int)actualHeight + margin * 2;
                int dpi = 96;
                RenderTargetBitmap rtb = new RenderTargetBitmap((int)renderWidth, (int)renderHeight, dpi, dpi, PixelFormats.Pbgra32);
                Rect rect;
                // 创建绘制视觉对象
                var drawingVisual = new DrawingVisual();
                using (var drawingContext = drawingVisual.RenderOpen())
                {
                    // 创建正确配置的VisualBrush
                    var visualBrush = new VisualBrush(element)
                    {
                        Stretch = Stretch.None, // 禁止拉伸
                        AlignmentX = AlignmentX.Center,   // 左对齐
                        AlignmentY = AlignmentY.Center,    // 上对齐
                        Viewbox = new Rect(0, 0, 1, 1), // 使用整个视觉内容
                        ViewboxUnits = BrushMappingMode.RelativeToBoundingBox
                    };
                    rect = new Rect(new Size(element.ActualWidth, element.ActualHeight));
                    // 绘制控件内容
                    drawingContext.DrawRectangle(visualBrush, null, rect);
                }
                rtb.Render(drawingVisual);
                // 设置默认编码器为PNG
                if (encoder == null)
                    encoder = new PngBitmapEncoder();
                //CroppedBitmap chained = new CroppedBitmap(rtb, new Int32Rect((int)rect.Left, (int)rect.Top, (int)rect.Width, (int)rect.Height));
                // 编码并保存图片
                encoder.Frames.Add(BitmapFrame.Create(rtb));
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    encoder.Save(stream);
                }
                return true;
            }
            catch (Exception ex)
            {
                // 记录日志
                NLogger.Instance.Error($"保存图片失败: {ex.Message}");
                return false;
            }
        }
        public static List<string> SaveMultipleControlsToImages(Dictionary<string, FrameworkElement> controls, string directoryPath, BitmapEncoder encoder = null)
        {
            var savedPaths = new List<string>();

            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            foreach (var control in controls)
            {
                try
                {
                    string fileName = $"{control.Key}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    string filePath = Path.Combine(directoryPath, fileName);

                    if (SaveControlToImage(control.Value, filePath, encoder))
                    {
                        savedPaths.Add(filePath);
                    }
                }
                catch (Exception ex)
                {
                    NLogger.Instance.Error($"保存控件 {control.Key} 失败: {ex.Message}");
                }
            }

            return savedPaths;
        }
    }
}
