using System.Drawing;

namespace TagCloud.Algorithm.Interfaces;

public interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, IRectangleGrid grid);
}