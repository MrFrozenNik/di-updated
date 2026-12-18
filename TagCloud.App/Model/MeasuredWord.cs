using System.Drawing;

namespace TagCloud.App.Model;

public record struct MeasuredWord(string Text, Size Size, int FontSize);