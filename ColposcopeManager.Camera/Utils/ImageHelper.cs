using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Camera.Utils
{
    public static class ImageHelper
    {
        /// <summary>
        /// 图片旋转
        /// </summary>
        /// <param name="image"></param>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static BitmapSource RotateImage(BitmapSource image, double angle)
        {
            TransformedBitmap rotatedImage = new TransformedBitmap(image, new RotateTransform(angle));
            return rotatedImage;
        }
        /// <summary>
        /// 图片反色
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        public static BitmapSource InvertImage(BitmapSource image)
        {
            if (image.Format != PixelFormats.Bgra32)
            {
                image = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0);
            }

            int width = image.PixelWidth;
            int height = image.PixelHeight;
            int stride = width * 4; // 4 bytes per pixel (Bgra32 format)
            byte[] pixels = new byte[height * stride];
            image.CopyPixels(pixels, stride, 0);

            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = (byte)(255 - pixels[i]); // Blue
                pixels[i + 1] = (byte)(255 - pixels[i + 1]); // Green
                pixels[i + 2] = (byte)(255 - pixels[i + 2]); // Red
                // Alpha channel remains unchanged
            }

            WriteableBitmap invertedImage = new WriteableBitmap(width, height, image.DpiX, image.DpiY, PixelFormats.Bgra32, null);
            invertedImage.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);

            return invertedImage;
        }
        /// <summary>
        /// 图片镜像
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        public static BitmapSource MirrorImage(BitmapSource image)
        {
            TransformedBitmap mirroredImage = new TransformedBitmap(image, new ScaleTransform(-1, 1));
            return mirroredImage;
        }
    }
    class InvertColorEffect : ShaderEffect
    {
        private static PixelShader pixelShader = new PixelShader { UriSource = new Uri("InvertColorEffect.ps", UriKind.Relative) };

        public InvertColorEffect()
        {
            PixelShader = pixelShader;
            UpdateShaderValue(InputProperty);
        }

        public static readonly DependencyProperty InputProperty = ShaderEffect.RegisterPixelShaderSamplerProperty("Input", typeof(InvertColorEffect), 0);

        public Brush Input
        {
            get { return (Brush)GetValue(InputProperty); }
            set { SetValue(InputProperty, value); }
        }
    }
}
