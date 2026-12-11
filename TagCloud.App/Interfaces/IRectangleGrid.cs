namespace TagCloud.App.Interfaces;

using System.Drawing;

public interface IRectangleGrid
{
    void Add(Rectangle rectangle);

    bool IntersectsAny(Rectangle candidate);
}