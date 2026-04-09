using OpenCvSharp;

namespace Neochi
{
    internal interface IFaceProcessor
    {
        // NOTE: 戻り値は実装するときに変更してください
        void Process(Mat image);
    }
}
