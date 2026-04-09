using System;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace Neochi
{
    public partial class Form1 : Form
    {
        private readonly ICameraProvider camera;
        private readonly PictureBox pictureBox;

        public Form1(ICameraProvider camera)
        {
            InitializeComponent();
            this.camera = camera;

            // --- 【テストコード】 ---

            // instance of the class that implements IFaceProcessor
            IFaceProcessor processor = new EyeAnalysis();

            // dummy data for testing (6 eye landmarks)
            var openEye = new OpenCvSharp.Point[]
            {
                new (0, 10), new (5, 5), new (15, 5), new (20, 10), new (15, 15), new (5, 15)
            };

            // call the method to calculate EAR
            double earValue = processor.CalcEyeAspectRatio(openEye);

            System.Diagnostics.Debug.WriteLine("*********************************");
            System.Diagnostics.Debug.WriteLine("INTERFACE TEST");
            System.Diagnostics.Debug.WriteLine($"RESULT (EAR): {earValue}");
            System.Diagnostics.Debug.WriteLine("*********************************");

            // --- 【テストコードここまで】 ---


            // 画像を表示するためのコンポーネント
            this.pictureBox = new PictureBox();
            this.pictureBox.Dock = DockStyle.Fill;
            this.pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pictureBox);

            // テスト用にフォームのウィンドウサイズを変更
            this.ClientSize = new System.Drawing.Size(1280, 720);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space)
            {
                using (var image = camera.ProvideCurrentFrame())
                {
                    Bitmap bitmap = BitmapConverter.ToBitmap(image);
                    this.pictureBox.Image = bitmap;
                }
            }
        }
    }
}
