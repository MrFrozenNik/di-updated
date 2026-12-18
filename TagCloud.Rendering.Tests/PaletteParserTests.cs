using FluentAssertions;
using NUnit.Framework;
using SkiaSharp;

namespace TagCloud.Rendering.Tests;

[TestFixture]
public class PaletteParserTests
{
    [TestCase("#FF0000", 0xFFFF0000u, TestName = "Red")]
    [TestCase("#1a2b3c", 0xFF1A2B3Cu, TestName = "Lowercase hex")]
    [TestCase("#80123456", 0x80123456u, TestName = "Alpha channel")]
    [TestCase("  #0000FF  ", 0xFF0000FFu, TestName = "Surrounding spaces")]
    public void ParsePalette_ShouldParseHexColor(string color, uint expected)
    {
        // Arrange
        var parser = new PaletteParser();

        // Act
        var palette = parser.ParsePalette([color]);

        // Assert
        palette.Should().Equal(new SKColor(expected));
    }

    [TestCase(TestName = "Color order and duplicates")]
    public void ParsePalette_ShouldPreserveOrderAndDuplicates()
    {
        // Arrange
        var parser = new PaletteParser();
        string[] colors = ["#FF0000", "#0000FF", "#FF0000"];

        // Act
        var palette = parser.ParsePalette(colors);

        // Assert
        palette.Should().Equal(SKColors.Red, SKColors.Blue, SKColors.Red);
    }

    [TestCase("#GG0000", TestName = "Invalid hex")]
    [TestCase("#12", TestName = "Incomplete color")]
    [TestCase("", TestName = "Empty color")]
    [TestCase("   ", TestName = "Blank color")]
    public void ParsePalette_ShouldThrow_WhenColorIsInvalid(string color)
    {
        // Arrange
        var parser = new PaletteParser();
        string[] colors = ["#000000", color];

        // Act+Assert
        var action = () => parser.ParsePalette(colors);
        action.Should().Throw<ArgumentException>().WithParameterName("colors");
    }
}
