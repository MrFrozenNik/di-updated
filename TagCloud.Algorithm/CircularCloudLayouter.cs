namespace TagCloud.Algorithm;

using System.Drawing;
using TagCloud.Algorithm.Interfaces;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

public class CircularCloudLayouter(LayouterSettings settings) : ICloudLayouter
{
    private readonly IRectangleGrid _grid = new RectangleGrid(settings);
    private readonly IRectanglePositionFinder _finder = new ArchimedSpiralPositionFinder(settings);

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        var nextPosition = _finder.GetNextRectanglePosition(rectangleSize, _grid);

        var rectangle = new Rectangle(nextPosition, rectangleSize);
        _grid.Add(rectangle);
        return rectangle;
    }
}