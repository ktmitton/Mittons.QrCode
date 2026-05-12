namespace Mittons.QrCode.Pixels
{
    public interface IPixel
    {
        byte BitDepth { get; }

        byte BitsPerPixel { get; }

        byte ColorType { get; }
    }
}
