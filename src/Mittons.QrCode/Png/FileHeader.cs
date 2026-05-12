using System.IO;
using System.Text;

namespace Mittons.QrCode.Png
{
    public class FileHeader
    {
        public static void Write(Stream stream)
        {
            stream.WriteByte(0x89);
            stream.Write(Encoding.ASCII.GetBytes("PNG"), 0, 3);
            // CRLF
            stream.WriteByte(0x0d);
            stream.WriteByte(0x0a);
            // EOF
            stream.WriteByte(0x1a);
            // LF
            stream.WriteByte(0x0a);
        }
    }
}
