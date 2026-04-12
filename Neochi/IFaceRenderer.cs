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
        void DrawAnalysis(Mat image, FaceAnalysisResult result);
    }
}
