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

        private readonly IFaceProcessor faceProcessor;
        private readonly CascadeClassifier faceCascade;

        private readonly IAlertService alertService;

        public Form1(ICameraProvider camera)
        {
            InitializeComponent();
            this.camera = camera;

            // init face processor and cascade classifier
            this.faceProcessor = new FaceLandmarks("shape_predictor_68_face_landmarks.dat");
            // init the Haar Cascade for face detection
            this.faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");

            //アラームの初期化
            this.alertService = new SoundManager("alarm.wav");

            // 画像を表示するためのコンポーネント
            this.pictureBox = new PictureBox();
            this.pictureBox.Dock = DockStyle.Fill;
            this.pictureBox.SizeMode = PictureBoxSizeMode.Zoom; // EDIT: byあき -- 画像の表示方法をZoomに変更
            this.Controls.Add(pictureBox);

            // テスト用にフォームのウィンドウサイズを変更
            this.ClientSize = new System.Drawing.Size(1280, 720);

            // ボタンにハンドラを追加
            button1.Click += AlertStartClick;
            button2.Click += AlertStopClick;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.F12) // EDIT: byあき -- F12キーで実行
            {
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

                            // [[[解析結果表示ここから-->]]]
                            // 描画
                            for (uint i = 0; i < 68; i++)
                            {
                                Cv2.Circle(image, result.AllPoints[i], 2, Scalar.Red, -1);
                                Cv2.PutText(image, i.ToString(), result.AllPoints[i], HersheyFonts.HersheyComplexSmall, 0.5, Scalar.White);
                            }

                            string[] lines = {
                                $"IsFaceDetected: {(result.IsFaceDetected ? "Yes" : "No")}",
                                $"AverageEAR: {result.AverageEAR:F2}",
                                $"RightEAR: {result.RightEAR:F2}",
                                $"LeftEAR: {result.LeftEAR:F2}"
                            };

                            //measures for texts
                            double fontScale = 0.7;
                            var fontFace = HersheyFonts.HersheyComplexSmall;
                            int maxLineWidth = 0;
                            int lineHeight = 0;
                            int verticalSpacing = 10;

                            // measures for background (black box)
                            foreach (var line in lines)
                            {
                                OpenCvSharp.Size size = Cv2.GetTextSize(line, fontFace, fontScale, 1, out int baseline);
                                if (size.Width > maxLineWidth) maxLineWidth = size.Width;
                                lineHeight = size.Height; // Height is usually consistent across lines
                            }
                            int padding = 15;
                            int boxWidth = maxLineWidth + (padding * 2);
                            int boxHeight = (lineHeight + verticalSpacing) * lines.Length + padding;
                            int boxX = image.Width - boxWidth - 10; // 10px from right edge
                            int boxY = 10; // 10px from top edge
                            Cv2.Rectangle(image, new OpenCvSharp.Rect(boxX, boxY, boxWidth, boxHeight), Scalar.Black, -1);

                            int textX = boxX + padding;
                            int textY = boxY + padding + lineHeight;

                            foreach (var line in lines)
                            {
                                Cv2.PutText(image, line, new OpenCvSharp.Point(textX, textY),
                                            fontFace, fontScale, Scalar.White, 1);
                                textY += lineHeight + verticalSpacing;
                            }
                            // [[[<--解析結果表示ここまで]]]

                            // NOTE: 結果をISleepDetectorに渡す
                        }
                    }
                    Bitmap bitmap = BitmapConverter.ToBitmap(image);
                    var oldImage = this.pictureBox.Image;
                    this.pictureBox.Image = bitmap;
                    oldImage?.Dispose();
                }
            }
        }
        private void AlertStartClick(object sender, EventArgs e)
        {
            alertService.AlertStart();
        }
        private void AlertStopClick(object sender, EventArgs e)
        {
            alertService.AlertStop();
        }
    }
}
