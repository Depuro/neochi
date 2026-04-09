using OpenCvSharp;

namespace Neochi
{
    public interface IFaceProcessor
    {
        // 
        double CalcEyeAspectRatio(OpenCvSharp.Point[] eyePoints);
    }
}
