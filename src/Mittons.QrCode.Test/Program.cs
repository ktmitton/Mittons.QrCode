using Mittons.QrCode;

var pngStream = Generator.GenerateCode("https://dukeofdumpsters.com", ImageFormat.Png, 200, 200, 5);
using (FileStream fs = new FileStream(@"C:\Users\kdriv\Desktop\Mittons.QrCode\src\Mittons.QrCode.Test\qr.png", FileMode.Create, FileAccess.ReadWrite))
{
    await pngStream.CopyToAsync(fs);
}

var svgStream = Generator.GenerateCode("https://dukeofdumpsters.com", ImageFormat.Svg, 200, 200, 5);
using (FileStream fs = new FileStream(@"C:\Users\kdriv\Desktop\Mittons.QrCode\src\Mittons.QrCode.Test\qr.svg", FileMode.Create, FileAccess.ReadWrite))
{
    await svgStream.CopyToAsync(fs);
}
