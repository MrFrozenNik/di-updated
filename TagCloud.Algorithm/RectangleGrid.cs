namespace TagCloud.Algorithm;

using System.Drawing;
using TagCloud.Algorithm.Interfaces;
using TagCloud.App.Model;

internal class RectangleGrid(LayouterSettings settings) : IRectangleGrid
{
    private readonly Dictionary<(int, int), List<Rectangle>> _grid = new();

    public void Add(Rectangle rectangle)
    {
        foreach (var cell in GetCoveredCells(rectangle))
        {
            if (!_grid.TryGetValue(cell, out var list))
            {
                _grid[cell] = [];
                list = _grid[cell];
            }

            list.Add(rectangle);
        }
    }

    public bool IntersectsAny(Rectangle candidate) => GetCoveredCells(candidate).Any(cell =>
        _grid.TryGetValue(cell, out var list) && list.Any(r => r.IntersectsWith(candidate)));

    private IEnumerable<(int X, int Y)> GetCoveredCells(Rectangle rectangle)
    {
        var left = GetSellIndex(rectangle.Left);
        var top = GetSellIndex(rectangle.Top);
        var right = GetSellIndex(rectangle.Right - 1);
        var bottom = GetSellIndex(rectangle.Bottom - 1);
        for (var x = left; x <= right; x++)
        {
            for (var y = top; y <= bottom; y++)
            {
                yield return (x, y);
            }
        }
    }

    private int GetSellIndex(int position) =>
        position >= 0 ? (position / settings.CellSize) + 1 : (position / settings.CellSize) - 1;
}