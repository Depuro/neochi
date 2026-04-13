using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Neochi.AnalysisResult;

namespace Neochi
{
    public interface IFaceRenderer
    {
        // Draws the analysis results on the given image, including landmarks and informational text.
        void DrawAnalysis(Mat image, FaceAnalysisResult result);
    }
}
