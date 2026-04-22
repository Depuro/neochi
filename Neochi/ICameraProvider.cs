using OpenCvSharp;

namespace Neochi
{
    public interface ICameraProvider
    {
        void Start();
        void Stop();
        Mat ProvideCurrentFrame();
    }
}
