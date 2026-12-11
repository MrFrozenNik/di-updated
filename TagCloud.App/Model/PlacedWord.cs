namespace TagCloud.App.Model;

using System.Drawing;

public record struct PlacedWord(string Text, Rectangle Bounds, int FontSize);