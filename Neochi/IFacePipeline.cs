using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;

namespace Neochi
{
    public interface IFacePipeline
    {
        // Executes the face processing pipeline on the given image: detects faces, processes them, and renders the results.
        void Execute(Mat image);
    }
}