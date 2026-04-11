using OpenCvSharp;

namespace Neochi
{
    public interface IFaceProcessor
    {
        AnalysisResult.FaceAnalysisResult ProcessFace(Mat frame, OpenCvSharp.Rect faceRect);
    }
}
