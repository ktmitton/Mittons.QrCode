namespace Mittons.QrCode.Hashing
{
    public sealed class Adler32
    {
        private const uint mod = 65521;

        public static uint HashToUInt32(byte[] data)
        {
            uint s1 = 1;
            uint s2 = 0;

            foreach (byte b in data)
            {
                s1 = (s1 + b) % mod;
                s2 = (s2 + s1) % mod;
            }

            return (s2 << 16) | s1;
        }
    }
}
