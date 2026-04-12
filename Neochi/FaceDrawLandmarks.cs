using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using static Neochi.AnalysisResult;

namespace Neochi
{
    internal class FaceDrawLandmarks : IFaceRenderer
    {
        public void DrawAnalysis(Mat image, FaceAnalysisResult result)
        {
            DrawLandmarkPoints(image, result);
            DrawInfoBox(image, result);
        }

        private static void DrawLandmarkPoints(Mat image, FaceAnalysisResult result)
        {
            for (uint i = 0; i < 68; i++)
            {
                Cv2.Circle(image, result.AllPoints[i], 2, Scalar.Red, -1);
                Cv2.PutText(image, i.ToString(), result.AllPoints[i], HersheyFonts.HersheyComplexSmall, 0.5, Scalar.White);
            }
        }

        private static void DrawInfoBox(Mat image, FaceAnalysisResult result)
        {
            string[] lines =
            {
                $"IsFaceDetected: {(result.IsFaceDetected ? "Yes" : "No")}",
                $"AverageEAR: {result.AverageEAR:F2}",
                $"RightEAR: {result.RightEAR:F2}",
                $"LeftEAR: {result.LeftEAR:F2}"
            };

            double fontScale = 0.7;
            var fontFace = HersheyFonts.HersheyComplexSmall;
            int maxLineWidth = 0;
            int lineHeight = 0;
            int verticalSpacing = 10;

            foreach (var line in lines)
            {
                var size = Cv2.GetTextSize(line, fontFace, fontScale, 1, out _);
                if (size.Width > maxLineWidth) maxLineWidth = size.Width;
                lineHeight = size.Height;
            }

            int padding = 15;
            int boxWidth = maxLineWidth + (padding * 2);
            int boxHeight = (lineHeight + verticalSpacing) * lines.Length + padding;
            int boxX = image.Width - boxWidth - 10;
            int boxY = 10;
            Cv2.Rectangle(image, new Rect(boxX, boxY, boxWidth, boxHeight), Scalar.Black, -1);

            int textX = boxX + padding;
            int textY = boxY + padding + lineHeight;

            foreach (var line in lines)
            {
                Cv2.PutText(image, line, new OpenCvSharp.Point(textX, textY), fontFace, fontScale, Scalar.White, 1);
                textY += lineHeight + verticalSpacing;
            }
        }
    }
}
