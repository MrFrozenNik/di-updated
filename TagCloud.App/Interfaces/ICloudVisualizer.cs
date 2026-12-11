namespace TagCloud.App.Interfaces;

using TagCloud.App.Model;

public interface ICloudVisualizer
{
    byte[] DrawColoredRectangles(IReadOnlyList<PlacedWord> words, string color, string font);
}