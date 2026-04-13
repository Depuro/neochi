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
            var boundedRect = new OpenCvSharp.Rect(
                Math.Clamp(faceRect.Left, 0, frame.Width - 1),
                Math.Clamp(faceRect.Top, 0, frame.Height - 1),
                Math.Clamp(faceRect.Width, 1, frame.Width - Math.Clamp(faceRect.Left, 0, frame.Width - 1)),
                Math.Clamp(faceRect.Height, 1, frame.Height - Math.Clamp(faceRect.Top, 0, frame.Height - 1))
            );

            // convert the face region to a Dlib image format
            using var faceMat = new Mat(frame, boundedRect);
            using var img = new Array2D<RgbPixel>(faceMat.Height, faceMat.Width);

            var indexer = faceMat.GetGenericIndexer<Vec3b>();
            for (int r = 0; r < faceMat.Height; r++)
            {
                for (int c = 0; c < faceMat.Width; c++)
                {
                    Vec3b color = indexer[r, c];
                    img[r][c] = new RgbPixel { Red = color.Item2, Green = color.Item1, Blue = color.Item0 };
                }
            }

            var dlibRect = new DlibDotNet.Rectangle(0, 0, faceMat.Width - 1, faceMat.Height - 1);

            // detect facial landmarks
            using var shape = _predictor.Detect(img, dlibRect);

            // capture all 68 points
            var allPoints = new OpenCvSharp.Point[68];
            for (uint i = 0; i < 68; i++)
            {
                var p = shape.GetPart(i);
                allPoints[i] = new OpenCvSharp.Point((int)p.X + boundedRect.Left, (int)p.Y + boundedRect.Top);
            }

            double lEar = CalcEyeAspectRatio(allPoints, 36);
            double rEar = CalcEyeAspectRatio(allPoints, 42);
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

        private static double GetDistance(OpenCvSharp.Point p1, OpenCvSharp.Point p2)
        {
            var dx = p1.X - p2.X;
            var dy = p1.Y - p2.Y;
            return Math.Sqrt((dx * dx) + (dy * dy));
        }

        private static double CalcEyeAspectRatio(OpenCvSharp.Point[] allPoints, int startIndex)
        {
            double v1 = GetDistance(allPoints[startIndex + 1], allPoints[startIndex + 5]);
            double v2 = GetDistance(allPoints[startIndex + 2], allPoints[startIndex + 4]);
            double h = GetDistance(allPoints[startIndex], allPoints[startIndex + 3]);
            if (h == 0) return 0;
            return (v1 + v2) / (2.0 * h);
        }
    }
}