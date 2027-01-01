using SkiaSharp;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates an avatar image with one color for a user.</summary>
public static class AvatarGenerator
{
    private const int SizePx = 128;

    /// <returns>
    ///     A PNG of 128 x 128 pixels. The color comes from the first three bytes of
    ///     <paramref name="userId" />, so the same ID always gives the same image.
    /// </returns>
    public static byte[] GeneratePng(Guid userId)
    {
        byte[] idBytes = userId.ToByteArray();
        SKColor color = new(idBytes[0], idBytes[1], idBytes[2]);

        using SKBitmap bitmap = new(SizePx, SizePx);
        bitmap.Erase(color);

        using SKImage image = SKImage.FromBitmap(bitmap);
        using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);

        return data.ToArray();
    }
}
