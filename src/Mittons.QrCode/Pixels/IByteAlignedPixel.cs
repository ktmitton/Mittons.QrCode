using System.IO;

namespace Mittons.QrCode.Pixels
{
    public interface IByteAlignedPixel : IPixel
    {
        void Write(Stream stream);
    }
}
