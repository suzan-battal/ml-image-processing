using System;

namespace DigitRecognition.Models
{
    /// <summary>
    /// Model katmanı: Girdi verisi
    /// 28x28 piksel görüntüyü temsil eder
    /// </summary>
    public class DigitData
    {
        // 784 elemanlı array (28 x 28 = 784 piksel)
        public float[] PixelValues { get; set; }

        public DigitData()
        {
            PixelValues = new float[784]; // 28x28
        }
    }
}
