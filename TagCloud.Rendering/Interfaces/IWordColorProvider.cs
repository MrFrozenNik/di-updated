using SkiaSharp;
using TagCloud.App.Model;

namespace TagCloud.Rendering.Interfaces;

public interface IWordColorProvider
{
    SKColor GetColor(PlacedWord word, IReadOnlyList<SKColor> palette);
}