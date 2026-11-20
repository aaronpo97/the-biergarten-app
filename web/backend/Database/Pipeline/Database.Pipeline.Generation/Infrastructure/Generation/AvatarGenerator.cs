using SkiaSharp;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates a deterministic, solid-color placeholder avatar image for a user.</summary>
public static class AvatarGenerator
{
    private const int SizePx = 128;

    /// <returns>
    ///     A 128x128 PNG whose fill color is derived from the first three bytes of
    ///     <paramref name="userId" />, so the same id always produces the same image.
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
