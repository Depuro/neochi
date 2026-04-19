using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using static Neochi.AnalysisResult;

namespace Neochi
{
    internal class MockRenderer: IFaceRenderer
    {
        public void DrawAnalysis(Mat image, FaceAnalysisResult result) { }
    }
}
