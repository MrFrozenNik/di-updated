using TagCloud.App.Model;

namespace TagCloud.App.Interfaces;

public interface ICloudVisualizer
{
    byte[] Render(IReadOnlyList<PlacedWord> words, RenderSettings settings);
}