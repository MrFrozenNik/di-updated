using System.Drawing;

namespace TagCloud.App.Model;

public record struct RenderSettings(
    string FontFamily,
    IReadOnlyList<string> Colors,
    Size? ImageSize = null,
    int BaseFontSize = RenderSettings.DefaultBaseFontSize,
    int WeightStep = RenderSettings.DefaultWeightStep,
    int WordPadding = RenderSettings.DefaultWordPadding)
{
    private const int DefaultBaseFontSize = 14;
    private const int DefaultWeightStep = 8;
    private const int DefaultWordPadding = 2;
}