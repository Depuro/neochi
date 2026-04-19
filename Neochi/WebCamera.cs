using System.Diagnostics;
using OpenCvSharp;

namespace Neochi
{
    internal class WebCamera : ICameraProvider
    {
        private VideoCapture capture;
        public void Start()
        {
            // カメラを開く
            this.capture = new VideoCapture(0);
        }

        public void Stop()
        {
            if (this.capture != null)
            {
                capture.Dispose();
            }
        }

        public Mat ProvideCurrentFrame()
        {
            if (!capture.IsOpened()) return null;
            // フレームを格納するMat
            Mat image = new Mat();
            // カメラから1フレーム読み込み、Matに格納
            capture.Read(image);

            if (image.Empty()) return null; // 読み込み失敗
            return image;
        }
    }
}
