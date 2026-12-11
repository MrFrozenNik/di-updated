namespace TagCloud.App.Interfaces;

using System.Drawing;

public interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, IRectangleGrid grid);
}