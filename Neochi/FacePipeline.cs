using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;

namespace Neochi
{
    public class FacePipeline : IFacePipeline
    {
        private readonly IFaceProcessor _faceProcessor;
        private readonly IFaceRenderer _renderer;
        private readonly CascadeClassifier _faceCascade;
        private readonly IAlertService _alert;
        private int nonFaceCount; //顔が検出されなかった回数

        public FacePipeline(IFaceProcessor faceProcessor, IFaceRenderer renderer, IAlertService alert)
        {
            _faceProcessor = faceProcessor;
            _renderer = renderer;
            _faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
            _alert = alert;
            nonFaceCount = 0;
        }

        public void Execute(Mat image)
        {
            using var gray = new Mat();
            Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);

            var detectedFaces = _faceCascade.DetectMultiScale(gray, 1.1, 5);

            if (detectedFaces.GetLength(0) == 0) 
            { 
                if(++nonFaceCount > 5)
                {
                    _alert.AlertStart();
                    nonFaceCount = 0; //止めた時にすぐまた鳴り始めないよう
                }
            }
            else
            {
                nonFaceCount = 0;
            }
            
            foreach (var rect in detectedFaces)
            {
                var result = _faceProcessor.ProcessFace(image, rect);
                _renderer.DrawAnalysis(image, result);
            }
        }
    }
}
