using System.Drawing;
using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagCloud.Algorithm.Interfaces;

namespace TagCloud.Algorithm.Tests;

[TestFixture]
public class CircularCloudLayouterTests
{
    [TestCase(1, 1, 0, 0)]
    [TestCase(35, 8, 82, 196)]
    public void PutNextRectangle_ShouldReturnAndAddRectangleAtFoundPosition(
        int width, int height, int x, int y)
    {
        var grid = A.Fake<IRectangleGrid>();
        var finder = A.Fake<IRectanglePositionFinder>();
        var layouter = new CircularCloudLayouter(grid, finder);
        var size = new Size(width, height);
        var position = new Point(x, y);
        A.CallTo(() => finder.GetNextRectanglePosition(size, grid)).Returns(position);

        var rectangle = layouter.PutNextRectangle(size);

        var expected = new Rectangle(position, size);
        rectangle.Should().Be(expected);
        A.CallTo(() => grid.Add(expected)).MustHaveHappenedOnceExactly();
    }
}
