namespace TeamFlow.Api.Services;

// Dosya tipini ilk byte'lardan (magic bytes) bulur; uzantıya ve istemcinin
// gönderdiği Content-Type'a güvenilmez ("resim.png" adlı bir script olabilir).
public static class ImageTypeDetector
{
    // png / jpeg / webp ise content type'ı, değilse null döner.
    public static string? Detect(ReadOnlySpan<byte> data)
    {
        ReadOnlySpan<byte> png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        ReadOnlySpan<byte> jpeg = [0xFF, 0xD8, 0xFF];

        if (data.StartsWith(png))
            return "image/png";
        if (data.StartsWith(jpeg))
            return "image/jpeg";
        // WEBP: "RIFF" + 4 byte boyut + "WEBP"
        if (data.Length >= 12
            && data[..4].SequenceEqual("RIFF"u8)
            && data[8..12].SequenceEqual("WEBP"u8))
            return "image/webp";

        return null;
    }
}
