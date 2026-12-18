using System.Drawing;
using SkiaSharp;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;
using TagCloud.Rendering.Interfaces;

namespace TagCloud.Rendering;

public class SkiaTagWordMeasurer(IFontSizeCalculator fontSizeCalculator) : ITextMeasurer
{
    public IReadOnlyList<MeasuredWord> Measure(IReadOnlyList<TagWord> words, RenderSettings settings)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(settings.WordPadding);

        using var typeFace = SKTypeface.FromFamilyName(settings.FontFamily);
        using var font = new SKFont(typeFace);

        var measuredWords = new List<MeasuredWord>(words.Count);

        foreach (var word in words)
        {
            var fontSize = fontSizeCalculator.GetFontSize(word.Weight, settings);

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fontSize);

            font.Size = fontSize;
            font.MeasureText(word.Value, out var textBounds);

            var size = GetWordSize(textBounds, settings.WordPadding);

            measuredWords.Add(new MeasuredWord(word.Value, size, fontSize));
        }

        return measuredWords;
    }

    private static Size GetWordSize(SKRect textBounds, int padding)
    {
        var totalPadding = 2 * padding;

        var width = (int)Math.Ceiling(textBounds.Width + totalPadding);
        var height = (int)Math.Ceiling(textBounds.Height + totalPadding);

        return new Size(width, height);
    }
}