using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagCloud.App.Model;
using TagCloud.Rendering.Interfaces;

namespace TagCloud.Rendering.Tests;

[TestFixture]
public class SkiaTagWordMeasurerTests
{
    private IFontSizeCalculator calculator = null!;
    private SkiaTagWordMeasurer measurer = null!;
    private RenderSettings settings;

    [SetUp]
    public void SetUp()
    {
        calculator = A.Fake<IFontSizeCalculator>();
        measurer = new SkiaTagWordMeasurer(calculator);
        settings = new RenderSettings("Arial", ["#000000"], WordPadding: 0);
    }

    [Test]
    public void Measure_ShouldPreserveTextOrderAndCalculatedFontSizes()
    {
        // Arrange
        TagWord[] words = [new("облако", 3), new("тег", 1)];
        A.CallTo(() => calculator.GetFontSize(3, settings)).Returns(32);
        A.CallTo(() => calculator.GetFontSize(1, settings)).Returns(16);

        // Act
        var result = measurer.Measure(words, settings);

        // Assert
        result.Select(word => word.Text).Should().Equal("облако", "тег");
        result.Select(word => word.FontSize).Should().Equal(32, 16);
        result.Should().OnlyContain(word => word.Size.Width > 0 && word.Size.Height > 0);
    }

    [TestCase(1, TestName = "One pixel padding")]
    [TestCase(5, TestName = "Five pixel padding")]
    public void Measure_ShouldAddPaddingOnEachSide(int padding)
    {
        // Arrange
        TagWord[] words = [new("облако", 1)];
        A.CallTo(() => calculator.GetFontSize(1, A<RenderSettings>._)).Returns(20);
        var original = measurer.Measure(words, settings).Single().Size;

        // Act
        var padded = measurer.Measure(words, settings with { WordPadding = padding }).Single().Size;

        // Assert
        padded.Width.Should().Be(original.Width + (2 * padding));
        padded.Height.Should().Be(original.Height + (2 * padding));
    }

    [Test]
    public void Measure_ShouldThrow_WhenPaddingIsNegative()
    {
        // Arrange
        var invalidSettings = settings with { WordPadding = -1 };
        A.CallTo(() => calculator.GetFontSize(1, invalidSettings)).Returns(20);

        // Act
        var action = () => measurer.Measure([new TagWord("тег", 1)], invalidSettings);

        // Assert
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [TestCase(0, TestName = "Zero font size")]
    [TestCase(-1, TestName = "Negative font size")]
    public void Measure_ShouldThrow_WhenFontSizeIsNotPositive(int fontSize)
    {
        // Arrange
        A.CallTo(() => calculator.GetFontSize(1, settings)).Returns(fontSize);

        // Act
        var action = () => measurer.Measure([new TagWord("тег", 1)], settings);

        // Assert
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Measure_ShouldReturnEmptyList_WhenThereAreNoWords()
    {
        // Arrange
        var words = Array.Empty<TagWord>();

        // Act
        var result = measurer.Measure(words, settings);

        // Assert
        result.Should().BeEmpty();
        A.CallTo(() => calculator.GetFontSize(A<int>._, A<RenderSettings>._)).MustNotHaveHappened();
    }
}