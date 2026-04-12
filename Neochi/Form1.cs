using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace Neochi
{
    public partial class Form1 : Form
    {
        private readonly ICameraProvider camera;
        private readonly PictureBox pictureBox;

        private readonly IFaceProcessor faceProcessor;
        private readonly IFaceRenderer _renderer;
        private readonly CascadeClassifier faceCascade;


        public Form1(ICameraProvider camera, IFaceProcessor faceProcessor, IFaceRenderer renderer)
        {
            InitializeComponent();
            this.camera = camera;
            this.faceProcessor = faceProcessor;
            this._renderer = renderer;

            // init the Haar Cascade for face detection
            this.faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");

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
        }

        private void ShowProcessedFaceImage()
        {
            // ストップウォッチ開始
            var sw = Stopwatch.StartNew();
            using (var image = camera.ProvideCurrentFrame())
            {
                if (image == null || image.Empty()) return;
                using (var gray = new Mat())
                {
                    // convert the image to grayscale for face detection
                    Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);

                    // detect faces in the image
                    var detectedFaces = faceCascade.DetectMultiScale(gray, 1.1, 5);


                    // run face processing for each detected face
                    foreach (var rect in detectedFaces)
                    {
                        // get the data back from the processor
                        var result = faceProcessor.ProcessFace(image, rect);

                        _renderer.DrawAnalysis(image, result);

                        // NOTE: 結果をISleepDetectorに渡す
                    }
                }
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
    }
}
