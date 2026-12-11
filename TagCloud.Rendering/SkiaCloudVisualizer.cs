namespace TagCloud.Rendering;

using System.Drawing;
using SkiaSharp;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

public class SkiaCloudVisualizer : ICloudVisualizer
{
    private const int Padding = 5;
    private readonly SKColor _backgroundColor = SKColors.White;

    public byte[] DrawColoredRectangles(IReadOnlyList<PlacedWord> words, string color, string font)
    {
        var bounds = words.Select(word => word.Bounds).DefaultIfEmpty(Rectangle.Empty).Aggregate(Rectangle.Union);

        using var bitmap = new SKBitmap(bounds.Width + (2 * Padding), bounds.Height + (2 * Padding));
        using var canvas = new SKCanvas(bitmap);
        using var typeFace = SKTypeface.FromFamilyName(font);
        using var skFont = new SKFont(typeFace);

        using var paint = new SKPaint();
        paint.Color = ParseColor(color);
        paint.IsAntialias = true;

        canvas.Clear(_backgroundColor);
        canvas.Translate(Padding - (float)bounds.Left, Padding - (float)bounds.Top);

        foreach (var word in words)
        {
            skFont.Size = word.FontSize;
            skFont.MeasureText(word.Text, out var textBounds);
            canvas.DrawText(
                word.Text,
                word.Bounds.Left - textBounds.Left,
                word.Bounds.Top - textBounds.Top,
                SKTextAlign.Left,
                skFont,
                paint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static SKColor ParseColor(string color)
    {
        if (!SKColor.TryParse(color, out var skColor))
        {
            skColor = SKColors.Black;
        }

        return skColor;
    }
}
