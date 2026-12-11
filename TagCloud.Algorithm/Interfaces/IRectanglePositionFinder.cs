namespace TagCloud.Algorithm.Interfaces;

using System.Drawing;

public interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, IRectangleGrid grid);
}