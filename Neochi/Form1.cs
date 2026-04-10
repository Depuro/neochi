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


        public Form1(ICameraProvider camera)
        {
            InitializeComponent();
            this.camera = camera;

            // init face processor and cascade classifier
            this.faceProcessor = new FaceLandmarks("shape_predictor_68_face_landmarks.dat");
            // init the Haar Cascade for face detection
            this.faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");

            // 画像を表示するためのコンポーネント
            this.pictureBox = new PictureBox();
            this.pictureBox.Dock = DockStyle.Fill;
            this.pictureBox.SizeMode = PictureBoxSizeMode.Zoom; // EDIT: byあき -- 画像の表示方法をZoomに変更
            this.Controls.Add(pictureBox);

            // テスト用にフォームのウィンドウサイズを変更
            this.ClientSize = new System.Drawing.Size(1280, 720);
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
                        Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
                        // detect faces in the grayscale image using the Haar Cascade
                        var detectedFaces = faceCascade.DetectMultiScale(gray, 1.1, 5);

                        // run face processing for each detected face
                        foreach (var rect in detectedFaces)
                        {
                            // draw the detected face rectangle
                            faceProcessor.ProcessFace(image, rect);
                        }
                    }
                    Bitmap bitmap = BitmapConverter.ToBitmap(image);
                    var oldImage = this.pictureBox.Image;
                    this.pictureBox.Image = bitmap;
                    oldImage?.Dispose();
                }
            }
        }
    }
}
