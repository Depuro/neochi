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
        void Execute(Mat image);
    }
}