
using FFMediaToolkit;
using FFMediaToolkit.Decoding;
using FFMediaToolkit.Encoding;
using FFMediaToolkit.Graphics;
using FFmpeg.AutoGen;
using Microsoft.SqlServer.Server;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Camera.Utils
{
    /// <summary>
    /// 录制参数
    /// </summary>
    public class VideoRecordingOptions
    {
        public int FPS { get; set; }
        public string OutputPath { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public VideoCodec Codec { get; set; }
        public VideoRecordingOptions()
        {
            Width = 640;
            Height = 320;
            Codec = VideoCodec.H264;
            FPS = 20;
        }
    }
    public class ScreenRecorderTool
    {

        #region Fields
        private bool isRecording;
        private VideoRecordingOptions Options;
        private MediaOutput videoWriter;
        private static object key = new object();
        #endregion
        /// <summary>
        /// 是否正在录制
        /// </summary>
        public bool IsRecording
        {
            get
            {
                lock (key)
                {
                    return isRecording;
                }
            }
            set
            {
                lock (key)
                {
                    isRecording = value;
                }
            }
        }
        private ScreenRecorderTool()
        {
            LoadFFmpegDll();
        }

        public static void LoadFFmpegDll()
        {

            if (!string.IsNullOrEmpty(FFmpegLoader.FFmpegVersion))
            {
                return;
            }
            var current = Environment.CurrentDirectory;
            if (!Environment.Is64BitProcess)
            {
                throw new Exception("x86环境不支持录制");
            }
            var probe = Path.Combine("ffmpeg");//相对路径
            while (current != null)
            {
                var ffmpegBinaryPath = Path.Combine(current, probe);
                if (Directory.Exists(ffmpegBinaryPath))
                {
                    Console.WriteLine($"FFmpeg binaries found in: {ffmpegBinaryPath}");
                    FFmpegLoader.FFmpegPath = ffmpegBinaryPath;
                    return;
                }
                current = Directory.GetParent(current)?.FullName;
            }
            throw new Exception("FFmpeg路径错误");
        }

        public ScreenRecorderTool(VideoRecordingOptions options) : this()
        {
            InitOption(options);
        }
        private void InitOption(VideoRecordingOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException("options");
            }
            Options = options;

            IsRecording = false;
            var saveDir = Path.GetDirectoryName(options.OutputPath);
            Directory.CreateDirectory(saveDir);
        }
        public void SetOptions(VideoRecordingOptions options)
        {
            InitOption(options);
        }



        /// <summary>
        /// 设置必要参数打开视频写入工具
        /// </summary>
        private void InitializeRecordingParameters()
        {
            if (!IsRecording)
            {
                IsRecording = true;

                VideoEncoderSettings settings = new VideoEncoderSettings(Options.Width, Options.Height, framerate: Options.FPS, codec: Options.Codec)
                {
                    EncoderPreset = EncoderPreset.Fast,
                    CRF = 17,
                };
                videoWriter = MediaBuilder.CreateContainer(Options.OutputPath).WithVideo(settings).Create();
            }
        }






        #region public method


        /// <summary>
        /// 打开视频流开始录制
        /// </summary>
        public void StartRecording()
        {
            if (Options == null)
            {
                throw new ArgumentNullException("options");
            }
            InitializeRecordingParameters();
            IsRecording = true;
            Console.WriteLine("开始录制...");
        }

        public void AddFrame(byte[] imageBytes)
        {
            using (MemoryStream ms = new MemoryStream(imageBytes))
            {
                Bitmap bitmap = new Bitmap(ms);
                AddFrame(bitmap);
            }
        }
        public void AddFrame(Bitmap bitmap)
        {
            lock (lockObject)
            {
                if (IsRecording && videoWriter != null)
                {
               
                    var rect = new Rectangle(System.Drawing.Point.Empty, bitmap.Size);
                    var bitLock = bitmap.LockBits(rect, ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                    var bitmapData = ImageData.FromPointer(bitLock.Scan0, ImagePixelFormat.Bgr24, bitmap.Size);
                    videoWriter.Video.AddFrame(bitmapData);
                    bitmap.UnlockBits(bitLock);
                }
            }
        }
        private static object lockObject = new object();
        /// <summary>
        /// 停止录制
        /// </summary>
        public void StopRecording()
        {
            lock (lockObject)
            {
                IsRecording = false;
                videoWriter.Video.Dispose();
                videoWriter.Dispose();
                GC.Collect();
            }
        }


        #endregion
    }

    public class VideoHelper
    {
        public static ImageData ReadVideoFrameToImageData(string fileName, int frameIndex)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    throw new ArgumentNullException("FileName");
                }
                var file = MediaFile.Open(fileName);
                if (file.Video.TryGetNextFrame(out ImageData imageData))
                {

                    return imageData;
                }
            }
            catch
            {

            }
            return default;
        }

        public unsafe static BitmapSource ReadVideoFrameToBitmapSource(string fileName, int frameIndex)
        {
            ScreenRecorderTool.LoadFFmpegDll();
            ImageData img = ReadVideoFrameToImageData(fileName, frameIndex);

            fixed (byte* ptr = img.Data)
            {
                return BitmapSource.Create(img.ImageSize.Width, img.ImageSize.Height, 96, 96, PixelFormats.Bgr24, null, new IntPtr(ptr), img.Data.Length, img.Stride);
            }
        }
    }
}

