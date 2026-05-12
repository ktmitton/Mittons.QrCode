using System.Collections;

namespace Mittons.QrCode.Pixels
{
    public class MonochromePixel : IBitAlignedPixel
    {
        public bool IsWhite { get; set; } = true;

        public byte BitDepth => 1;

        public byte BitsPerPixel => 1;

        public byte ColorType => 0;

        public void Write(BitArray bitArray, int position)
        {
            int bytePosition = position / 8;
            int bitWithinBytePosition = position % 8;
            int bitPadding = bytePosition * 8;
            int bitWithinArrayPosition = bitPadding + 7 - bitWithinBytePosition;
            bitArray[bitWithinArrayPosition] = IsWhite;
        }
    }
}
