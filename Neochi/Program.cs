using OpenCvSharp;

namespace Neochi
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            WebCamera camera = new WebCamera();
            camera.Start();
            var processor = new FaceAnalyzeLandmarks("shape_predictor_68_face_landmarks.dat");
            // var renderer = new FaceDrawLandmarks();
            var renderer = new MockRenderer();
            var alert = new SoundManager("alarm.wav");
            var pipeline = new FacePipeline(processor, renderer, alert);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(camera, pipeline,alert, false));

        }
    }
}