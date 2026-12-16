using System.Drawing;

namespace TagCloud.Algorithm.Interfaces;

public interface IRectangleGrid
{
    void Add(Rectangle rectangle);

    bool IntersectsAny(Rectangle candidate);
}