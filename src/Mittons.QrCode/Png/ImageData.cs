using System;
using System.IO;
using System.IO.Compression;
using System.IO.Hashing;
using System.Text;
using System.Threading;
using Mittons.QrCode.Extensions;
using Mittons.QrCode.Hashing;
using Mittons.QrCode.Pixels;

namespace Mittons.QrCode.Png
{
    public class ImageData<T> where T : IPixel, new()
    {
        public Scanline<T>[] Scanlines { get; set; }

        public ImageData(Scanline<T>[] scanlines)
        {
            Scanlines = scanlines;
        }

        public const byte CompressionMethodAndFlags = 0x08;

        public CompressionLevel CompressionLevel = CompressionLevel.Optimal;

        public byte CompressionLevelFlag
        {
            get
            {
                switch (CompressionLevel)
                {
                    case CompressionLevel.NoCompression:
                        return 0;
                    case CompressionLevel.Fastest:
                        return 1 << 6;
                    default:
                        return 3 << 6;
                }
            }
        }

        public byte AdditionalFlagsAndCheckBits
        {
            get
            {
                var remainder = (CompressionMethodAndFlags * 256 + CompressionLevelFlag) % 31;

                var checkValue = remainder == 0 ? 0 : (31 - remainder);

                return Convert.ToByte(CompressionLevelFlag | checkValue);
            }
        }

        public void Write(MemoryStream stream, CancellationToken cancellationToken = default)
        {
            var startPosition = stream.Position;

            // 0-3
            stream.WriteInt32BigEndian(0);

            // 4-9
            stream.Write(Encoding.ASCII.GetBytes("IDAT"), 0, 4);
            stream.WriteByte(CompressionMethodAndFlags);
            stream.WriteByte(AdditionalFlagsAndCheckBits);

            using MemoryStream uncompressedData = new MemoryStream();
            foreach (var line in Scanlines)
            {
                line.Write(uncompressedData);
            }
            uncompressedData.Seek(0, SeekOrigin.Begin);

            uint zlibHash = Adler32.HashToUInt32(uncompressedData.ToArray());

            uncompressedData.Seek(0, SeekOrigin.Begin);

            using (DeflateStream compressor = new DeflateStream(stream, CompressionMode.Compress, true))
            {
                uncompressedData.CopyTo(compressor);
                uncompressedData.Flush();
            }

            stream.WriteUInt32BigEndian(zlibHash);

            stream.Position = startPosition;

            stream.WriteUInt32BigEndian(Convert.ToUInt32(stream.Length - stream.Position - 8));

            var crc32 = new Crc32();
            crc32.Append(stream);

            stream.WriteUInt32BigEndian(crc32.GetCurrentHashAsUInt32());
        }
    }
}
