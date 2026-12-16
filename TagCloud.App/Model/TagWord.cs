using System.Drawing;

namespace TagCloud.App.Model;

public record struct TagWord(string Value, Size PixelSize, int FontSize);