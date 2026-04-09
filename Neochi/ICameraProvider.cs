using OpenCvSharp;

namespace Neochi
{
    internal interface ICameraProvider
    {
        Mat ProvideCurrentFrame();
    }
}
