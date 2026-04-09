using OpenCvSharp;

namespace Neochi
{
    public interface ICameraProvider
    {
        Mat ProvideCurrentFrame();
    }
}
