using TagCloud.App.Model;

namespace TagCloud.App.Interfaces;

public interface ICloudVisualizer
{
    byte[] DrawColoredRectangles(IReadOnlyList<PlacedWord> words, string color, string font);
}