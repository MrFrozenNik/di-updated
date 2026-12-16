using System.Drawing;

namespace TagCloud.App.Model;

public record struct PlacedWord(string Text, Rectangle Bounds, int FontSize);