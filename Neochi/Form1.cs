using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using OpenCvSharp.Extensions;

namespace Neochi
{
    public partial class Form1 : Form
    {
        private readonly ICameraProvider camera;
        private readonly PictureBox pictureBox;
        private readonly IFacePipeline _pipeline;
        private readonly IAlertService _alert;

        public Form1(ICameraProvider camera, IFacePipeline pipeline, IAlertService alert)
        {
            InitializeComponent();
            this.camera = camera;
            this._pipeline = pipeline;
            this._alert = alert;

            // 画像を表示するためのコンポーネント
            this.pictureBox = new PictureBox();
            this.pictureBox.Dock = DockStyle.Fill;
            this.pictureBox.SizeMode = PictureBoxSizeMode.Zoom; // EDIT: byあき -- 画像の表示方法をZoomに変更
            this.Controls.Add(pictureBox);

            // テスト用にフォームのウィンドウサイズを変更
            this.ClientSize = new System.Drawing.Size(1280, 720);

            // 定期的に実行するためのタイマーを作成
            var timer = new System.Windows.Forms.Timer();

            timer.Interval = 500; // ms
            timer.Tick += (sender, e) =>
            {
                ShowProcessedFaceImage();
            };
            timer.Start();

            button1.Click += AlertStartClick;
            button2.Click += AlertStopClick;
        }

        private void ShowProcessedFaceImage()
        {
            // ストップウォッチ開始
            var sw = Stopwatch.StartNew();
            using (var image = camera.ProvideCurrentFrame())
            {
                if (image == null || image.Empty()) return;

                _pipeline.Execute(image);

                // 画像を表示
                Bitmap bitmap = BitmapConverter.ToBitmap(image);
                var oldImage = this.pictureBox.Image;
                this.pictureBox.Image = bitmap;
                oldImage?.Dispose();
            }

            // ストップウォッチ終了
            sw.Stop();
            Debug.WriteLine($"image processing: {sw.ElapsedMilliseconds}ms");
        }
        private void AlertStartClick(object sender, EventArgs e)
        {
            _alert.AlertStart();
        }
        private void AlertStopClick(object sender, EventArgs e)
        {
            _alert.AlertStop();
        }
    }
}
