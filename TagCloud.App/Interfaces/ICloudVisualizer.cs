namespace TagCloud.App.Interfaces;

using TagCloud.App.Model;

public interface ICloudVisualizer
{
    void DrawColoredRectangles(string path, IReadOnlyList<PlacedWord> words, string color, string font);
}