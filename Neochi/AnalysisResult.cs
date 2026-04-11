namespace Neochi
{
    public class AnalysisResult
    {
        public struct FaceAnalysisResult
        {
            public double LeftEAR { get; set; }
            public double RightEAR { get; set; }
            public double AverageEAR { get; set; }
            public OpenCvSharp.Point[] AllPoints { get; set; } // Keep these for drawing
            public bool IsFaceDetected { get; set; }
        }
    }
}
