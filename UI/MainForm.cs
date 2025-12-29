using System;
using System.Drawing;
using System.Windows.Forms;
using DigitRecognition.Services;
using DigitRecognition.Models;

namespace DigitRecognition.UI
{
    /// <summary>
    /// UI Katmanı: Ana form
    /// </summary>
    public partial class MainForm : Form
    {
        private Bitmap _canvas;
        private Graphics _graphics;
        private Point? _lastPoint;
        private ImageProcessor _imageProcessor;
        private DigitRecognitionService _recognitionService;

        // UI Controls
        private PictureBox pictureBox;
        private Button btnClear;
        private Button btnRecognize;
        private Label lblResult;
        private Label lblConfidence;

        public MainForm()
        {
            InitializeComponent();
            _imageProcessor = new ImageProcessor();
            _recognitionService = new DigitRecognitionService();
            InitializeCanvas();
        }

        private void InitializeComponent()
        {
            this.Text = "El Yazısı Rakam Tanıma - ML & Image Processing";
            this.Size = new Size(600, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // PictureBox (Çizim alanı)
            pictureBox = new PictureBox
            {
                Location = new Point(20, 20),
                Size = new Size(400, 400),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;

            // Temizle butonu
            btnClear = new Button
            {
                Text = "Temizle",
                Location = new Point(440, 20),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btnClear.Click += BtnClear_Click;

            // Tanı butonu
            btnRecognize = new Button
            {
                Text = "Tanı",
                Location = new Point(440, 70),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White
            };
            btnRecognize.Click += BtnRecognize_Click;

            // Sonuç etiketi
            lblResult = new Label
            {
                Text = "Rakam: -",
                Location = new Point(440, 140),
                Size = new Size(120, 60),
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Güven skoru etiketi
            lblConfidence = new Label
            {
                Text = "Güven: -",
                Location = new Point(440, 210),
                Size = new Size(120, 30),
                Font = new Font("Segoe UI", 10f),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Kontrolleri ekle
            this.Controls.Add(pictureBox);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnRecognize);
            this.Controls.Add(lblResult);
            this.Controls.Add(lblConfidence);
        }

        private void InitializeCanvas()
        {
            _canvas = _imageProcessor.CreateBlankCanvas(400, 400);
            _graphics = Graphics.FromImage(_canvas);
            _graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            pictureBox.Image = _canvas;
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            _lastPoint = e.Location;
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && _lastPoint.HasValue)
            {
                using (Pen pen = new Pen(Color.Black, 15))
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    _graphics.DrawLine(pen, _lastPoint.Value, e.Location);
                }
                _lastPoint = e.Location;
                pictureBox.Invalidate();
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            _lastPoint = null;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _graphics.Clear(Color.White);
            pictureBox.Invalidate();
            lblResult.Text = "Rakam: -";
            lblConfidence.Text = "Güven: -";
        }

        private void BtnRecognize_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Görüntüyü işle
                float[] pixels = _imageProcessor.ProcessImage(_canvas);

                // 2. ML ile tahmin yap
                var prediction = _recognitionService.Predict(pixels);

                // 3. Sonucu göster
                lblResult.Text = $"Rakam: {prediction.PredictedLabel}";
                float confidence = prediction.Score[prediction.PredictedLabel] * 100;
                lblConfidence.Text = $"Güven: {confidence:F1}%";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Tanıma Hatası", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _graphics?.Dispose();
                _canvas?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
