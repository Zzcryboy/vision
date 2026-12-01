using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace vision.Service
{
    internal class HImageWrapper
    {
        public HObject Image { get; }

        public HImageWrapper(HObject img)
        {
            // 空图直接返回
            if (img == null || !img.IsInitialized())
            {
                HOperatorSet.GenEmptyObj(out HObject empty);
                Image = empty;
                return;
            }

            // 正确签名：CopyObj(源,  out 目标, 1, -1)
            HOperatorSet.CopyObj(img, out HObject copied, 1, -1);
            Image = copied;
        }

        public void Dispose()
        {
            Image?.Dispose();
        }



    }
}
