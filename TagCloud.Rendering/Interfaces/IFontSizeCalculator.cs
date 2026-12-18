using TagCloud.App.Model;

namespace TagCloud.Rendering.Interfaces;

public interface IFontSizeCalculator
{
    int GetFontSize(int weight, RenderSettings settings);
}