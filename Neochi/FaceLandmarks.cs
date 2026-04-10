using System.Linq;
using OpenCvSharp;
using DlibDotNet;

namespace Neochi
{
    public class FaceLandmarks : IFaceProcessor
    {
        private readonly ShapePredictor _predictor;

        public FaceLandmarks(string modelPath)
        {
            // load the shape predictor model
            _predictor = ShapePredictor.Deserialize(modelPath);
        }

        public void ProcessFace(Mat frame, OpenCvSharp.Rect faceRect)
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

            // [[[描画ここから-->]]]
            // map the shape points to OpenCvSharp.Point array
            for (uint i = 0; i < shape.Parts; i++)
            {
                var p = shape.GetPart(i);
                Cv2.Circle(frame, (int)p.X, (int)p.Y, 2, Scalar.Red, -1);
                Cv2.PutText(frame, i.ToString(), new OpenCvSharp.Point(p.X, p.Y),
                            HersheyFonts.HersheyComplexSmall, 0.5, Scalar.White);
            }
            // [[[<--描画ここまで]]]
        }
        // インターフェースを満たすために空実装
        public double CalcEyeAspectRatio(OpenCvSharp.Point[] eyePoints){return 0.0;}
    }
}