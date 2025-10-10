using System;
using static System.Net.Mime.MediaTypeNames;

namespace ColposcopeManager.Camera
{
    public struct VideoResolution
    {
        public int Width { get; }
        public int Height { get; }

        public VideoResolution(string resolution)
        {
            var temp = Deserialize(resolution);
            Width = temp.Width;
            Height = temp.Height;
        }
        public VideoResolution(int width, int height)
        {
            Width = width;
            Height = height;
        }
        public static VideoResolution FomatTo(string resolution)
        {
            try
            {
                var temp = Deserialize(resolution);
                return new VideoResolution(temp.Width, temp.Height);
            }
            catch
            {
                return new VideoResolution(0, 0);
            }
        }
        private static VideoResolution Deserialize(string resolution)
        {
            if (string.IsNullOrWhiteSpace(resolution))
                throw new ArgumentException("Resolution cannot be blank", nameof(resolution));
            if (!resolution.Contains("x"))
                throw new ArgumentException("Resolution must be in the format WIDTHxHEIGHT", nameof(resolution));
            var parts = resolution.Split('x');
            if (parts.Length != 2) throw new ArgumentException("Resolution must be in the format WIDTHxHEIGHT", nameof(resolution));
            if (!int.TryParse(parts[0], out var width)) throw new ArgumentException("Width must be a valid integer", nameof(resolution));
            if (!int.TryParse(parts[1], out var height)) throw new ArgumentException("Height must be a valid integer", nameof(resolution));
            return new VideoResolution(width, height);
        }

        public override string ToString()
        {
            return $"{Width}x{Height}";
        }
        public bool Equals(VideoResolution other)
        {
            return Width == other.Width && Height == other.Height;
        }

    }
}
