using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;

namespace Neochi
{
    // NOTE: implement this in IFaceProcessor later
    internal class EyeAnalysis
    {
        public double CalcEyeAspectRatio(OpenCvSharp.Point[] eyePoints)
        {
            // 2 pairs of vertical eye landmarks (x, y) coordinates
            double v1 = GetDistance(eyePoints[1], eyePoints[5]);
            double v2 = GetDistance(eyePoints[2], eyePoints[4]);

            // horizontal eye landmark (x, y) coordinate
            double h = GetDistance(eyePoints[0], eyePoints[3]);

            // eye aspect ratio = (vertical1 + vertical2) / (2.0 * horizontal)
            return (v1 + v2) / (2.0 * h);
        }
        private double GetDistance(OpenCvSharp.Point p1, OpenCvSharp.Point p2)
        {
            return Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
        }

        public void RunTest()
        {
            // dummy data for testing
            OpenCvSharp.Point[] eyePoints = new OpenCvSharp.Point[]
            {
                new (0, 10),  // p1
                new (5, 5),   // p2
                new (15, 5),  // p3
                new (20, 10), // p4
                new (15, 15), // p5
                new (5, 15)   // p6
            };
            double ear = CalcEyeAspectRatio(eyePoints);
            Console.WriteLine($"Eye Aspect Ratio: {ear}");
        }
    }
}
