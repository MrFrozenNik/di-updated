using TagCloud.App.Model;
using TagCloud.Rendering.Interfaces;

namespace TagCloud.Rendering;

public class LinearFontSizeCalculator : IFontSizeCalculator
{
    public int GetFontSize(int weight, RenderSettings settings)
        => settings.BaseFontSize + (weight * settings.WeightStep);
}