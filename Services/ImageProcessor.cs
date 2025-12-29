using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace DigitRecognition.Services
{
    /// <summary>
    /// Servis katmanı: Görüntü işleme
    /// Matematiksel işlemler: Grayscale, normalizasyon, yeniden boyutlandırma
    /// </summary>
    public class ImageProcessor
    {
        private const int TARGET_SIZE = 28; // MNIST standart boyutu

        /// <summary>
        /// Bitmap'i işleyerek 784 elemanlı float array'e dönüştürür
        /// </summary>
        public float[] ProcessImage(Bitmap originalImage)
        {
            // 1. Yeniden boyutlandır (28x28)
            Bitmap resized = ResizeImage(originalImage, TARGET_SIZE, TARGET_SIZE);

            // 2. Grayscale'e çevir ve normalize et
            float[] pixels = new float[TARGET_SIZE * TARGET_SIZE];

            for (int y = 0; y < TARGET_SIZE; y++)
            {
                for (int x = 0; x < TARGET_SIZE; x++)
                {
                    Color pixel = resized.GetPixel(x, y);

                    // Grayscale dönüşümü (matematiksel formül)
                    // Gray = 0.299*R + 0.587*G + 0.114*B
                    float gray = (pixel.R * 0.299f) + (pixel.G * 0.587f) + (pixel.B * 0.114f);

                    // Normalizasyon (0-255 → 0-1 arası)
                    float normalized = gray / 255.0f;

                    // MNIST formatı için ters çevir (beyaz=1, siyah=0)
                    pixels[y * TARGET_SIZE + x] = 1.0f - normalized;
                }
            }

            resized.Dispose();
            return pixels;
        }

        /// <summary>
        /// Bicubic interpolation ile yeniden boyutlandırma
        /// </summary>
        private Bitmap ResizeImage(Bitmap image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        /// <summary>
        /// Çizim alanını temizle
        /// </summary>
        public Bitmap CreateBlankCanvas(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
            }
            return bitmap;
        }
    }
}
