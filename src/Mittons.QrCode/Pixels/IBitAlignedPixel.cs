using System.Collections;

namespace Mittons.QrCode.Pixels
{
    public interface IBitAlignedPixel : IPixel
    {
        void Write(BitArray bitArray, int position);
    }
}
