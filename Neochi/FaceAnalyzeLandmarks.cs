using System.Linq;
using System.Drawing.Text;
using OpenCvSharp;
using DlibDotNet;

namespace Neochi
{
    public class FaceAnalyzeLandmarks : IFaceProcessor
    {
        private readonly ShapePredictor _predictor;

        public FaceAnalyzeLandmarks(string modelPath)
        {
            // load the shape predictor model
            _predictor = ShapePredictor.Deserialize(modelPath);
        }

        public AnalysisResult.FaceAnalysisResult ProcessFace(Mat frame, OpenCvSharp.Rect faceRect)
        {
            using var img = new Array2D<RgbPixel>(frame.Height, frame.Width);

            var indexer = frame.GetGenericIndexer<Vec3b>();
            {
                for (int r = 0; r < frame.Height; r++)
                {
                    for (int c = 0; c < frame.Width; c++)
                    {
                        Vec3b color = indexer[r, c];
                        // BGR -> RGB
                        img[r][c] = new RgbPixel { Red = color.Item2, Green = color.Item1, Blue = color.Item0 };
                    }
                }
            }
            // convert OpenCvSharp.Rect to DlibDotNet.Rectangle
            var dlibRect = new DlibDotNet.Rectangle(
                faceRect.Left, faceRect.Top, faceRect.Right, faceRect.Bottom
            );

            // predict 68 landmarks
            using var shape = _predictor.Detect(img, dlibRect);

            // capture all 68 points
            var allPoints = new OpenCvSharp.Point[68];
            for (uint i = 0; i < 68; i++)
            {
                var p = shape.GetPart(i);
                allPoints[i] = new OpenCvSharp.Point((int)p.X, (int)p.Y);
            }

            var leftEye = allPoints.Skip(36).Take(6).ToArray();
            var rightEye = allPoints.Skip(42).Take(6).ToArray();

            double lEar = CalcEyeAspectRatio(leftEye);
            double rEar = CalcEyeAspectRatio(rightEye);
            double avg = (lEar + rEar) / 2.0;

            return new AnalysisResult.FaceAnalysisResult
            {
                LeftEAR = lEar,
                RightEAR = rEar,
                AverageEAR = avg,
                AllPoints = allPoints,
                IsFaceDetected = true
            };
        }

        private double GetDistance(OpenCvSharp.Point p1, OpenCvSharp.Point p2)
        {
            return Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
        }

        private double CalcEyeAspectRatio(OpenCvSharp.Point[] eyePoints)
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
    }
}