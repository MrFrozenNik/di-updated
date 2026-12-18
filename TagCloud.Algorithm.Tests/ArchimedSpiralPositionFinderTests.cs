using System.Drawing;
using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagCloud.Algorithm.Interfaces;
using TagCloud.App.Model;

namespace TagCloud.Algorithm.Tests;

[TestFixture]
public class ArchimedSpiralPositionFinderTests
{
    private ArchimedSpiralPositionFinder finder = null!;
    private IRectangleGrid grid = null!;
    private List<Rectangle> rectangles = null!;

    [SetUp]
    public void SetUp()
    {
        var settings = new LayouterSettings(CellSize: 5, SearchStepPixels: 2, TurnSpacingDivisor: 8);
        finder = new ArchimedSpiralPositionFinder(settings);
        rectangles = [];
        grid = A.Fake<IRectangleGrid>();
        A.CallTo(() => grid.IntersectsAny(A<Rectangle>._))
            .ReturnsLazily((Rectangle candidate) => rectangles.Any(candidate.IntersectsWith));
    }

    [TestCase(0, 10, TestName = "Zero Width")]
    [TestCase(10, 0, TestName = "Zero Height")]
    [TestCase(0, 0, TestName = "Zero Sides")]
    [TestCase(-1, -1, TestName = "Negative Sides")]
    [TestCase(-1, 10, TestName = "Negative Width")]
    [TestCase(10, -1, TestName = "Negative Height")]
    public void GetNextRectanglePosition_ShouldThrow_WhenSizeIsInvalid(int width, int height)
    {
        var action = () => finder.GetNextRectanglePosition(new Size(width, height), grid);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [TestCase(10, 6, -5, -3)]
    [TestCase(20, 20, -10, -10)]
    [TestCase(5, 3, -2, -2)]
    [TestCase(1, 1, 0, 0)]
    [TestCase(35, 8, -18, -4)]
    public void GetNextRectanglePosition_ShouldCenterFirstRectangleAtOrigin(
        int width, int height, int expectedX, int expectedY)
    {
        var position = finder.GetNextRectanglePosition(new Size(width, height), grid);

        position.Should().Be(new Point(expectedX, expectedY));
    }

    [TestCase(20, 10)]
    [TestCase(3, 3)]
    public void GetNextRectanglePosition_ShouldNotIntersectExistingRectangle(int width, int height)
    {
        var size = new Size(width, height);
        var first = new Rectangle(finder.GetNextRectanglePosition(size, grid), size);
        rectangles.Add(first);

        var second = new Rectangle(finder.GetNextRectanglePosition(size, grid), size);

        second.IntersectsWith(first).Should().BeFalse();
    }

    [Test]
    public void GetNextRectanglePosition_ShouldPlaceSecondRectangleNearFirst()
    {
        var size = new Size(10, 10);
        rectangles.Add(new Rectangle(finder.GetNextRectanglePosition(size, grid), size));

        var position = finder.GetNextRectanglePosition(size, grid);

        var x = position.X + (size.Width / 2.0);
        var y = position.Y + (size.Height / 2.0);
        Math.Sqrt((x * x) + (y * y)).Should().BeLessThan(15);
    }

    [Test]
    public void GetNextRectanglePosition_ShouldFormApproximatelyCircularCloud()
    {
        var size = new Size(10, 10);
        const int count = 100;

        for (var i = 0; i < count; i++)
        {
            var position = finder.GetNextRectanglePosition(size, grid);
            rectangles.Add(new Rectangle(position, size));
        }

        var bounds = rectangles.Aggregate(Rectangle.Union);
        var aspectRatio = bounds.Width / (double)bounds.Height;
        aspectRatio.Should().BeInRange(0.9, 1.1);

        var expectedRadius = Math.Sqrt(count * size.Width * size.Height / Math.PI);
        var maxRadius = rectangles.Max(GetFarthestCornerDistance);
        maxRadius.Should().BeInRange(expectedRadius, expectedRadius * 1.3);
    }

    private static double GetFarthestCornerDistance(Rectangle rectangle)
    {
        var x = Math.Max(Math.Abs(rectangle.Left), Math.Abs(rectangle.Right));
        var y = Math.Max(Math.Abs(rectangle.Top), Math.Abs(rectangle.Bottom));
        return Math.Sqrt((x * x) + (y * y));
    }
}
