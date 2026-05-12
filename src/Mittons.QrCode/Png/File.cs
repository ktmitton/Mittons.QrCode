using System.IO;
using Mittons.QrCode.Pixels;

namespace Mittons.QrCode.Png
{
    public class Png<T> where T : IPixel, new()
    {
        public ImageHeader ImageHeader { get; set; }

        public ImageData<T> ImageData { get; set; }

        public Png(ImageHeader imageHeader, ImageData<T> imageData)
        {
            ImageHeader = imageHeader;
            ImageData = imageData;
        }

        public void Write(MemoryStream stream)
        {
            FileHeader.Write(stream);
            ImageHeader.Write(stream);
            ImageData.Write(stream);
            ImageTrailer.Write(stream);
        }
    }
}
