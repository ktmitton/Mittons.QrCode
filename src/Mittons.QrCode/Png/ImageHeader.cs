using System;
using System.IO;
using System.IO.Hashing;
using System.Text;
using Mittons.QrCode.Extensions;

namespace Mittons.QrCode.Png
{
    public class ImageHeader
    {
        public int Width { get; set; }

        public int Height { get; set; }

        public byte BitDepth { get; set; }

        public byte ColorType { get; set; }

        public const byte CompressionMethod = 0;

        public const byte FilterMethod = 0;

        public const byte InterlaceMethod = 0;

        public int ContentSize => ((Width / 8) + Math.Min(Width % 8, 1)) * Height;

        public void Write(Stream stream)
        {
            byte[] widthBytes = BitConverter.GetBytes(Width);
            byte[] heightBytes = BitConverter.GetBytes(Height);
            byte[] content = new byte[]
            {
                widthBytes[3], widthBytes[2], widthBytes[1], widthBytes[0],
                heightBytes[3], heightBytes[2], heightBytes[1], heightBytes[0],
                BitDepth,
                ColorType,
                CompressionMethod,
                FilterMethod,
                InterlaceMethod,
            };

            stream.WriteInt32BigEndian(content.Length);

            stream.Write(Encoding.ASCII.GetBytes("IHDR"), 0, 4);
            stream.Write(content, 0, content.Length);

            stream.Seek(-(content.Length + 4), SeekOrigin.Current);

            var crc32 = new Crc32();
            crc32.Append(stream);

            stream.WriteUInt32BigEndian(crc32.GetCurrentHashAsUInt32());
        }
    }
}
