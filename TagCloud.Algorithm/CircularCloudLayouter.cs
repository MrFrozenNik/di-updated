namespace TagCloud.Algorithm;

using System.Drawing;
using TagCloud.App.Interfaces;

public class CircularCloudLayouter : ICloudLayouter
{
    private readonly IRectanglePositionFinder _finder;

    private readonly IRectangleGrid _grid;

    public CircularCloudLayouter(Point center, int medianRectangleSideLength = 5)
    {
        Center = center;
        _finder = new ArchimedSpiralPositionFinder(Center);
        _grid = new RectangleGrid(medianRectangleSideLength);
    }

    public Point Center { get; }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        var nextPosition = _finder.GetNextRectanglePosition(rectangleSize, _grid);

        var rectangle = new Rectangle(nextPosition, rectangleSize);
        _grid.Add(rectangle);
        return rectangle;
    }
}