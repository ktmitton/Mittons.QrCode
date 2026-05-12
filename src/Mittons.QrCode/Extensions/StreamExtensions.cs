using System.Buffers.Binary;
using System.IO;

namespace Mittons.QrCode.Extensions
{
    public static class StreamExtensions
    {
        public static void WriteInt32BigEndian(this Stream stream, int value)
        {
            byte[] buffer = new byte[4];

            BinaryPrimitives.WriteInt32BigEndian(buffer, value);

            stream.Write(buffer, 0, buffer.Length);
        }

        public static void WriteUInt32BigEndian(this Stream stream, uint value)
        {
            byte[] buffer = new byte[4];

            BinaryPrimitives.WriteUInt32BigEndian(buffer, value);

            stream.Write(buffer, 0, buffer.Length);
        }
    }
}
