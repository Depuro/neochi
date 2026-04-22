using System.Diagnostics;
using OpenCvSharp;

namespace Neochi
{
    internal class WebCamera : ICameraProvider
    {
        private VideoCapture capture;
        public void Start()
        {
            if (capture == null)
            {
                // カメラを開く
                capture = new VideoCapture(0);
                return;
            }

            if (!capture.IsOpened())
            {
                // カメラを開く
                capture = new VideoCapture(0);
                return;
            }
        }

        public void Stop()
        {
            if (capture == null) return;
            capture.Dispose();
            // Disposeをすると、再度Startできないため、一度nullにする
            capture = null;
        }

        public Mat ProvideCurrentFrame()
        {
            if (capture == null) return null;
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
