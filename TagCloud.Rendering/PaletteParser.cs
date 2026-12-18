using SkiaSharp;
using TagCloud.Rendering.Interfaces;

namespace TagCloud.Rendering;

public class PaletteParser : IPaletteParser
{
    public IReadOnlyList<SKColor> ParsePalette(IReadOnlyList<string> colors)
    {
        var palette = colors.Select(color =>
            !SKColor.TryParse(color.Trim(), out var parsed)
                ? throw new ArgumentException("Неверный цвет!", nameof(colors))
                : parsed);
        return [.. palette];
    }
}