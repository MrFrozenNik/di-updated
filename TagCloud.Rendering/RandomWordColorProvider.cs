using SkiaSharp;
using TagCloud.App.Model;
using TagCloud.Rendering.Interfaces;

namespace TagCloud.Rendering;

public class RandomWordColorProvider : IWordColorProvider
{
    public SKColor GetColor(PlacedWord word, IReadOnlyList<SKColor> palette) => palette[Random.Shared.Next(palette.Count)];
}