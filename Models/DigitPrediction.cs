using System;

namespace DigitRecognition.Models
{
    /// <summary>
    /// Model katmanı: Tahmin sonucu
    /// </summary>
    public class DigitPrediction
    {
        // Tahmin edilen rakam (0-9)
        public uint PredictedLabel { get; set; }

        // Her rakam için olasılık skorları
        public float[] Score { get; set; }
    }
}
