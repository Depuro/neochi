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
            var processor = new FaceLandmarks("shape_predictor_68_face_landmarks.dat");
            var renderer = new DrawLandmarks();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(camera, processor, renderer));

        }
    }
}