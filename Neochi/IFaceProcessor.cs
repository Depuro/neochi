using OpenCvSharp;

namespace Neochi
{
    public interface IFaceProcessor
    {
        // NOTE: 戻り値は実装するときに変更してください
        void Process(Mat image);
    }
}
