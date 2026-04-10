using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;

namespace Neochi
{
    internal class EyeAnalysis : IFaceProcessor
    {
        // インターフェースを満たすために空実装
        public void ProcessFace(Mat frame, OpenCvSharp.Rect faceRect){}
        public double CalcEyeAspectRatio(OpenCvSharp.Point[] eyePoints)
        {
            // 2 pairs of vertical eye landmarks (x, y) coordinates
            double v1 = GetDistance(eyePoints[1], eyePoints[5]);
            double v2 = GetDistance(eyePoints[2], eyePoints[4]);

            // horizontal eye landmark (x, y) coordinate
            double h = GetDistance(eyePoints[0], eyePoints[3]);

            // eye aspect ratio = (vertical1 + vertical2) / (2.0 * horizontal)
            if (h == 0) return 0;
            return (v1 + v2) / (2.0 * h);
        }
        private double GetDistance(OpenCvSharp.Point p1, OpenCvSharp.Point p2)
        {
            return Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
        }
    }
}
