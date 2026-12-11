namespace TagCloud.App.Model;

using System.Drawing;

public record struct TagWord(string Value, Size PixelSize, int FontSize);