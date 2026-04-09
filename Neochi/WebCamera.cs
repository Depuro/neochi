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
            capture.Dispose();
        }

        public Mat ProvideCurrentFrame()
        {
            // フレームを格納するMat
            if (!capture.IsOpened()) return null;
            // カメラから1フレーム読み込み、Matに格納
            Mat image = new Mat();
            capture.Read(image);

            if (image.Empty()) return null; // 読み込み失敗
            return image;
        }
    }
}
