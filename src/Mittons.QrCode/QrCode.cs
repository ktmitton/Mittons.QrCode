using System;
using System.Linq;
using System.IO;
using System.Xml.Linq;
using Mittons.QrCode.Png;
using Mittons.QrCode.Pixels;
using ZXing.QrCode.Internal;

namespace Mittons.QrCode
{
    public class Generator
    {
        public static MemoryStream GenerateCode(string content, ImageFormat imageFormat = ImageFormat.Svg, int preferredWidth = 0, int preferredHeight = 0, int preferredMargin = 0)
            => GenerateCode(
                content: content,
                errorCorrectionLevel: ErrorCorrectionLevel.L,
                imageFormat: imageFormat,
                preferredWidth: preferredWidth,
                preferredHeight: preferredHeight,
                preferredMargin: preferredMargin
            );

        public static MemoryStream GenerateCode(string content, ErrorCorrectionLevel errorCorrectionLevel, ImageFormat imageFormat = ImageFormat.Svg, int preferredWidth = 0, int preferredHeight = 0, int preferredMargin = 0)
        {
            var code = Encoder.encode(content, errorCorrectionLevel);

            switch (imageFormat)
            {
                case ImageFormat.Svg:
                    return RenderMatrixAsSvg(
                        matrix: code.Matrix,
                        preferredWidth: preferredWidth,
                        preferredHeight: preferredHeight,
                        preferredMargin: preferredMargin
                    );
                case ImageFormat.Png:
                    return RenderMatrixAsPng(
                        matrix: code.Matrix,
                        preferredWidth: preferredWidth,
                        preferredHeight: preferredHeight,
                        preferredMargin: preferredMargin
                    );
                default:
                    throw new ArgumentException($"Unsupported image format [{imageFormat}]");
            }
        }

        private static MemoryStream RenderMatrixAsSvg(ByteMatrix matrix, int preferredWidth, int preferredHeight, int preferredMargin)
        {
            int imageWidth = Math.Max(matrix.Width + preferredMargin * 2, preferredWidth);
            int imageHeight = Math.Max(matrix.Height + preferredMargin * 2, preferredHeight);

            int viewboxWidth = matrix.Width + preferredMargin * 2;
            int viewboxHeight = matrix.Height + preferredMargin * 2;

            XNamespace ns = "http://www.w3.org/2000/svg";

            XDocument xmlDocument = new XDocument(
                new XElement(
                    ns + "svg",
                    new XAttribute("width", imageWidth),
                    new XAttribute("height", imageHeight),
                    new XAttribute("viewBox", $"0 0 {viewboxWidth} {viewboxHeight}"),
                    new XElement(
                        ns + "defs",
                        new XElement(
                            ns + "rect",
                            new XAttribute("id", "pixel"),
                            new XAttribute("width", "1"),
                            new XAttribute("height", "1"),
                            new XAttribute("fill", "black"),
                            new XAttribute("stroke", "none")
                        )
                    ),
                    new XElement(
                        ns + "rect",
                        new XAttribute("x", "0"),
                        new XAttribute("y", "0"),
                        new XAttribute("width", "100%"),
                        new XAttribute("height", "100%"),
                        new XAttribute("fill", "white")
                    )
                )
            );

            for (int y = 0; y < matrix.Array.Length; ++y)
            {
                for (int x = 0; x < matrix.Array[y].Length; ++x)
                {
                    if (matrix.Array[y][x] == 0)
                    {
                        continue;
                    }

                    xmlDocument.Root.Add(
                        new XElement(
                            ns + "use",
                            new XAttribute("href", "#pixel"),
                            new XAttribute("x", x + preferredMargin),
                            new XAttribute("y", y + preferredMargin)
                        )
                    );
                }
            }

            MemoryStream memoryStream = new MemoryStream();

            xmlDocument.Save(memoryStream);

            memoryStream.Seek(0, SeekOrigin.Begin);

            return memoryStream;
        }

        private static MemoryStream RenderMatrixAsPng(ByteMatrix matrix, int preferredWidth, int preferredHeight, int preferredMargin)
        {
            int codeWidth = matrix.Width;
            int codeHeight = matrix.Height;

            int imageWidth = Math.Max(codeWidth + preferredMargin * 2, preferredWidth);
            int imageHeight = Math.Max(codeHeight + preferredMargin * 2, preferredHeight);

            int heightScale = imageHeight / (codeHeight + preferredMargin * 2);
            int widthScale = imageWidth / (codeWidth + preferredMargin * 2);

            int smallestScale = Math.Min(heightScale, widthScale);
            int topPadding = (imageHeight - (codeHeight * smallestScale)) / 2;
            int leftPadding = (imageWidth - (codeWidth * smallestScale)) / 2;

            Scanline<MonochromePixel>[] scanlines = Enumerable.Range(0, imageHeight)
                .Select(_ => new Scanline<MonochromePixel>(imageWidth))
                .ToArray();

            for (int codeRow = 0; codeRow < matrix.Height; ++codeRow)
            {
                int yModifier = topPadding + (codeRow * smallestScale);
                for (int codeColumn = 0; codeColumn < matrix.Width; ++codeColumn)
                {
                    var isWhite = matrix.Array[codeRow][codeColumn] == 0;

                    int xModifier = leftPadding + codeColumn * smallestScale;

                    for (int x = 0; x < smallestScale; ++x)
                    {
                        for (int y = 0; y < smallestScale; ++y)
                        {
                            scanlines[yModifier + y].Pixels[xModifier + x] = new MonochromePixel()
                            {
                                IsWhite = isWhite,
                            };
                        }
                    }
                }
            }

            var png = new Png<MonochromePixel>(
                new ImageHeader()
                {
                    Width = imageWidth,
                    Height = imageHeight,
                    BitDepth = 1,
                    ColorType = 0,
                },
                new ImageData<MonochromePixel>(scanlines)
            );

            MemoryStream memoryStream = new MemoryStream();
            png.Write(memoryStream);

            memoryStream.Seek(0, SeekOrigin.Begin);

            return memoryStream;
        }
    }
}
