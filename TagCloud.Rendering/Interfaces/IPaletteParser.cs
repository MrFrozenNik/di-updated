using SkiaSharp;

namespace TagCloud.Rendering.Interfaces;

public interface IPaletteParser
{
    IReadOnlyList<SKColor> ParsePalette(IReadOnlyList<string> colors);
}