using System.Drawing;
using SkiaSharp;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;
using TagCloud.Rendering.Interfaces;

namespace TagCloud.Rendering;

public class SkiaCloudVisualizer(IWordColorProvider colorProvider, IPaletteParser parser) : ICloudVisualizer
{
    private const int Padding = 5;

    public byte[] Render(IReadOnlyList<PlacedWord> words, RenderSettings settings)
    {
        var palette = parser.ParsePalette(settings.Colors);
        var bounds = GetCloudBounds(words);

        var imageSize = settings.ImageSize ?? new Size(bounds.Width + (2 * Padding), bounds.Height + (2 * Padding));

        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(imageSize.Width, 2 * Padding);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(imageSize.Height, 2 * Padding);

        using var bitmap = new SKBitmap(imageSize.Width, imageSize.Height);
        using var canvas = new SKCanvas(bitmap);

        canvas.Clear(SKColors.White);
        TransformCanvas(canvas, bounds, imageSize);

        DrawWords(canvas, words, settings.FontFamily, palette);

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        return data.ToArray();
    }

    private static (float X, float Y) GetCenteredWordCoordinates(PlacedWord word, SKRect textBounds)
    {
        var x = word.Bounds.Left + (word.Bounds.Width / 2f) - textBounds.MidX;
        var y = word.Bounds.Top + (word.Bounds.Height / 2f) - textBounds.MidY;
        return (x, y);
    }


    private static void TransformCanvas(SKCanvas canvas, Rectangle bounds, Size imageSize)
    {
        var scaleX = (imageSize.Width - (2f * Padding)) / bounds.Width;
        var scaleY = (imageSize.Height - (2f * Padding)) / bounds.Height;

        var scale = Math.Min(scaleX, scaleY);

        canvas.Translate(imageSize.Width / 2f, imageSize.Height / 2f);
        canvas.Scale(scale);
        canvas.Translate(-bounds.Left - (bounds.Width / 2f), -bounds.Top - (bounds.Height / 2f));
    }


    private static Rectangle GetCloudBounds(IReadOnlyList<PlacedWord> words) => words.Select(word => word.Bounds)
        .DefaultIfEmpty(new Rectangle(0, 0, 1, 1)).Aggregate(Rectangle.Union);

    private void DrawWords(
        SKCanvas canvas,
        IReadOnlyList<PlacedWord> words,
        string fontFamily,
        IReadOnlyList<SKColor> palette)
    {
        using var typeFace = SKTypeface.FromFamilyName(fontFamily);
        using var font = new SKFont(typeFace);

        using var paint = new SKPaint();

        foreach (var word in words)
        {
            font.Size = word.FontSize;
            paint.Color = colorProvider.GetColor(word, palette);
            font.MeasureText(word.Text, out var textBounds);

            var (x, y) = GetCenteredWordCoordinates(word, textBounds);
            canvas.DrawText(word.Text, x, y, SKTextAlign.Left, font, paint);
        }
    }
}