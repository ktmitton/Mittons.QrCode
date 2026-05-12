using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mittons.QrCode.Pixels;

namespace Mittons.QrCode.Png
{
    public class Scanline<T> where T : IPixel, new()
    {
        public T[] Pixels { get; set; }

        public Scanline(T[] pixels)
        {
            Pixels = pixels;
        }

        public Scanline(int width)
        {
            Pixels = Enumerable.Range(0, width).Select(__ => new T()).ToArray();
        }

        private const byte FilterType = 0; // "None"

        public async void Write(Stream stream)
        {
            stream.WriteByte(FilterType);

            switch (Pixels)
            {
                case IEnumerable<IBitAlignedPixel> bitAlignedPixels:
                    int bitsPerPixel = Pixels.FirstOrDefault()?.BitsPerPixel ?? 0;
                    int bitsPerLine = bitsPerPixel * Pixels.Count();

                    int bytesPerLine = (bitsPerLine / 8) + Math.Min(bitsPerLine % 8, 1);

                    BitArray bitArray = new BitArray(bytesPerLine * 8);

                    int position = 0;

                    foreach (var pixel in bitAlignedPixels)
                    {
                        pixel.Write(bitArray, position++);
                    }

                    byte[] bytes = new byte[bytesPerLine];
                    bitArray.CopyTo(bytes, 0);

                    stream.Write(bytes, 0, bytes.Length);

                    break;
                case IEnumerable<IByteAlignedPixel> byteAlignedPixels:
                    foreach (var pixel in byteAlignedPixels)
                    {
                        pixel.Write(stream);
                    }

                    break;
                default:
                    throw new NotImplementedException($"{GetType()} support has not been implemented yet.");
            }
        }
    }
}
