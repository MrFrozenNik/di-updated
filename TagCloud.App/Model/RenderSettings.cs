using System.Drawing;

namespace TagCloud.App.Model;

public record struct RenderSettings(string FontFamily, IReadOnlyList<string> Colors, Size? ImageSize = null, int BaseFontSize = 14, int WeightStep = 4, int WordPadding = 4);