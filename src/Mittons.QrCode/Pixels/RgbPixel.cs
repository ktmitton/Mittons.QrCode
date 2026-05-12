using System.IO;

namespace Mittons.QrCode.Pixels
{
    public class RgbPixel : IByteAlignedPixel
    {
        public byte Red { get; set; }

        public byte Blue { get; set; }

        public byte Green { get; set; }

        public byte BitDepth => 8;

        public byte BitsPerPixel => 24;

        public byte ColorType => 3;

        public void Write(Stream stream)
        {
            stream.WriteByte(Red);
            stream.WriteByte(Blue);
            stream.WriteByte(Green);
        }
    }
}
