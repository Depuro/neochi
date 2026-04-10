using OpenCvSharp;

namespace Neochi
{
    public interface IFaceProcessor
    {
        // Predict facial landmarks and process them
        void ProcessFace(Mat frame, OpenCvSharp.Rect faceRect);
        // EAR (Eye Aspect Ratio) calculation method
        double CalcEyeAspectRatio(OpenCvSharp.Point[] eyePoints);
    }
}
