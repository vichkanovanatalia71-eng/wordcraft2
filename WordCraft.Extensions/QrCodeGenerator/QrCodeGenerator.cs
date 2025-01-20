using QRCoder;

namespace WordCraft.Extensions.QrCodeGenerator;

public static class QrCodeGenerator
{
    public static readonly string QrPrefix = "https://web-staging.word-craft.surdo.org.ua?";
    public static byte[] GenerateQrCode(string text)
    {
        using var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
        var pngByteQrCode = new PngByteQRCode(qrCodeData);
        return pngByteQrCode.GetGraphic(20);
    }
}
