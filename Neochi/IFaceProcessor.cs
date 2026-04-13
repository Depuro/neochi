using OpenCvSharp;

namespace Neochi
{
    public interface IFaceProcessor
    {
        // Processes a face in the given frame and returns the analysis result.
        AnalysisResult.FaceAnalysisResult ProcessFace(Mat frame, OpenCvSharp.Rect faceRect);
    }
}
