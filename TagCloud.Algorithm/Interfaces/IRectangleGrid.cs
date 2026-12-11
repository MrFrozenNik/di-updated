namespace TagCloud.Algorithm.Interfaces;

using System.Drawing;

public interface IRectangleGrid
{
    void Add(Rectangle rectangle);

    bool IntersectsAny(Rectangle candidate);
}