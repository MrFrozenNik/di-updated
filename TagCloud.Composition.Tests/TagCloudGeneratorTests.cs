using System.Drawing;
using Autofac;
using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

namespace TagCloud.Composition.Tests;

[TestFixture]
public class TagCloudGeneratorTests
{
    private const string Text = "кот пёс кот";
    private readonly TextSettings textSettings = new(new HashSet<string> { "digits" });
    private readonly RenderSettings renderSettings = new("Arial", ["#000000"]);
    private readonly LayouterSettings[] settings = [new(5, 2, 8), new(10, 1, 4)];

    private ITagWordParser parser = null!;
    private ITextMeasurer measurer = null!;
    private ICloudVisualizer visualizer = null!;
    private List<ICloudLayouter> layouters = null!;
    private IContainer container = null!;
    private TagCloudGenerator generator = null!;

    [SetUp]
    public void SetUp()
    {
        parser = A.Fake<ITagWordParser>();
        measurer = A.Fake<ITextMeasurer>();
        visualizer = A.Fake<ICloudVisualizer>();
        layouters = [];

        var builder = new ContainerBuilder();
        builder.Register(_ =>
        {
            var layouter = A.Fake<ICloudLayouter>();
            var origin = new Point(layouters.Count, 0);
            A.CallTo(() => layouter.PutNextRectangle(A<Size>._))
                .ReturnsLazily((Size size) => new Rectangle(origin, size));
            layouters.Add(layouter);
            return layouter;
        }).InstancePerLifetimeScope();

        container = builder.Build();
        generator = new TagCloudGenerator(parser, measurer, visualizer, container);
    }

    [TearDown]
    public void TearDown()
    {
        container.Dispose();
    }

    [Test]
    public async Task GenerateAsync_ShouldPassTextAndSettingsToParserAsync()
    {
        // Arrange
        const string input = "Кот\nПёс 123";

        // Act
        await generator.GenerateAsync(input, textSettings, renderSettings, settings);

        // Assert
        A.CallTo(() => parser.GetTagWordsAsync(input, textSettings)).MustHaveHappenedOnceExactly();
    }

    [Test]
    public async Task GenerateAsync_ShouldParseTextOnlyOnceAsync()
    {
        // Arrange
        LayouterSettings[] clouds = [settings[0], settings[1], settings[0]];

        // Act
        await generator.GenerateAsync(Text, textSettings, renderSettings, clouds);

        // Assert
        A.CallTo(() => parser.GetTagWordsAsync(A<string>._, A<TextSettings>._)).MustHaveHappenedOnceExactly();
    }

    [Test]
    public async Task GenerateAsync_ShouldPassParsedWordsToMeasurerAsync()
    {
        // Arrange
        TagWord[] words = [new("кот", 2), new("пёс", 1)];
        A.CallTo(() => parser.GetTagWordsAsync(Text, textSettings)).Returns(words);

        // Act
        await generator.GenerateAsync(Text, textSettings, renderSettings, settings);

        // Assert
        A.CallTo(() => measurer.Measure(A<IReadOnlyList<TagWord>>.That.IsSameSequenceAs(words), renderSettings))
            .MustHaveHappened();
    }

    [Test]
    public async Task GenerateAsync_ShouldPlaceEveryMeasuredWordAsync()
    {
        // Arrange
        MeasuredWord[] words = [new("кот", new Size(45, 20), 24), new("пёс", new Size(32, 15), 16)];
        A.CallTo(() => measurer.Measure(A<IReadOnlyList<TagWord>>._, renderSettings)).Returns(words);

        // Act
        await generator.GenerateAsync(Text, textSettings, renderSettings, [settings[0]]);

        // Assert
        var layouter = layouters.Single();
        foreach (var word in words)
        {
            A.CallTo(() => layouter.PutNextRectangle(word.Size)).MustHaveHappenedOnceExactly();
        }
    }

    [TestCase(1, TestName = "One image")]
    [TestCase(2, TestName = "Two images")]
    public async Task GenerateAsync_ShouldReturnOneImagePerSettingsAsync(int count)
    {
        // Arrange
        var clouds = settings[..count];

        // Act
        var result = await generator.GenerateAsync(Text, textSettings, renderSettings, clouds);

        // Assert
        result.Should().HaveCount(count);
    }

    [Test]
    public async Task GenerateAsync_ShouldCreateIndependentLayoutersAsync()
    {
        // Arrange
        LayouterSettings[] clouds = [settings[0], settings[0]];

        // Act
        await generator.GenerateAsync(Text, textSettings, renderSettings, clouds);

        // Assert
        layouters.Should().HaveCount(2);
        layouters[0].Should().NotBeSameAs(layouters[1]);
    }

    [Test]
    public async Task GenerateAsync_ShouldRenderEachCloudOnceAsync()
    {
        // Arrange
        MeasuredWord[] words = [new("кот", new Size(45, 20), 24)];
        A.CallTo(() => measurer.Measure(A<IReadOnlyList<TagWord>>._, renderSettings)).Returns(words);
        var renderedOrigins = new List<Point>();
        A.CallTo(() => visualizer.Render(A<IReadOnlyList<PlacedWord>>._, A<RenderSettings>._))
            .Invokes((IReadOnlyList<PlacedWord> placed, RenderSettings _) =>
                renderedOrigins.Add(placed.Single().Bounds.Location));

        // Act
        await generator.GenerateAsync(Text, textSettings, renderSettings, settings);

        // Assert
        renderedOrigins.Should().BeEquivalentTo(new[] { new Point(0, 0), new Point(1, 0) });
    }

    [Test]
    public async Task GenerateAsync_ShouldReturnEmptyCollection_WhenNoLayouterSettingsAsync()
    {
        // Arrange
        var clouds = Array.Empty<LayouterSettings>();

        // Act
        var result = await generator.GenerateAsync(Text, textSettings, renderSettings, clouds);

        // Assert
        result.Should().BeEmpty();
    }
}
