using System.IO;
using System.IO.Hashing;
using System.Text;
using Mittons.QrCode.Extensions;

namespace Mittons.QrCode.Png
{
    public class ImageTrailer
    {
        public static void Write(Stream stream)
        {
            stream.WriteUInt32BigEndian(0);
            stream.Write(Encoding.ASCII.GetBytes("IEND"), 0, 4);

            stream.Seek(-4, SeekOrigin.Current);

            var crc32 = new Crc32();
            crc32.Append(stream);

            stream.WriteUInt32BigEndian(crc32.GetCurrentHashAsUInt32());
        }
    }
}
