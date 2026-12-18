using System.Drawing;
using TagCloud.Algorithm.Interfaces;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

namespace TagCloud.Algorithm;

public class CircularCloudLayouter(IRectangleGrid grid, IRectanglePositionFinder finder) : ICloudLayouter
{
    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        var nextPosition = finder.GetNextRectanglePosition(rectangleSize, grid);

        var rectangle = new Rectangle(nextPosition, rectangleSize);
        grid.Add(rectangle);
        return rectangle;
    }
}