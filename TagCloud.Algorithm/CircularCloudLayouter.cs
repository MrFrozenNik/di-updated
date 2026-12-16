using System.Drawing;
using TagCloud.Algorithm.Interfaces;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

namespace TagCloud.Algorithm;

public class CircularCloudLayouter(LayouterSettings settings) : ICloudLayouter
{
    private readonly IRectangleGrid grid = new RectangleGrid(settings);
    private readonly IRectanglePositionFinder finder = new ArchimedSpiralPositionFinder(settings);

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        var nextPosition = finder.GetNextRectanglePosition(rectangleSize, grid);

        var rectangle = new Rectangle(nextPosition, rectangleSize);
        grid.Add(rectangle);
        return rectangle;
    }
}