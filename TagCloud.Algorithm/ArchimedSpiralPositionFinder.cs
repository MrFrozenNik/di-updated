using System.Drawing;
using TagCloud.Algorithm.Interfaces;
using TagCloud.App.Model;

namespace TagCloud.Algorithm;

internal class ArchimedSpiralPositionFinder(LayouterSettings settings) : IRectanglePositionFinder
{
    private const double MaxAngleStepRadians = Math.PI / 18;
    private static readonly PointF SpiralCenter = new(0, 0);

    private readonly double searchStepPixels = settings.SearchStepPixels;
    private readonly double turnSpacingDivisor = settings.TurnSpacingDivisor;
    private readonly Dictionary<Size, double> lastAngleBySize = new();

    public Point GetNextRectanglePosition(Size rectangleSize, IRectangleGrid grid)
    {
        if (rectangleSize.Height <= 0 || rectangleSize.Width <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rectangleSize),
                rectangleSize,
                "Rectangle's size must be positive integer!");
        }

        var startAngle = lastAngleBySize.GetValueOrDefault(rectangleSize);

        foreach (var (spiralPoint, angle) in GetSpiralPoints(rectangleSize, startAngle))
        {
            var rectangleLeftTop = GetRectangleLeftTop(spiralPoint, rectangleSize);
            if (grid.IntersectsAny(new Rectangle(rectangleLeftTop, rectangleSize)))
            {
                continue;
            }

            lastAngleBySize[rectangleSize] = angle;
            return rectangleLeftTop;
        }

        throw new InvalidOperationException("The spiral is infinite!");
    }

    private static Point GetRectangleLeftTop(PointF spiralPoint, Size rectangleSize) =>
        new()
        {
            X = (int)Math.Round(spiralPoint.X - (rectangleSize.Width / 2.0)),
            Y = (int)Math.Round(spiralPoint.Y - (rectangleSize.Height / 2.0)),
        };

    private double GetSpiralStretchingSpeed(Size rectangleSize)
    {
        var turnSpacing = Math.Min(rectangleSize.Width, rectangleSize.Height) / turnSpacingDivisor;
        var radialGrowthPerRadian = turnSpacing / (2 * Math.PI);
        return radialGrowthPerRadian;
    }

    private double GetAngleStep(double radial, double radialGrowthPerRadian)
    {
        var angleSpeed = Math.Sqrt((radialGrowthPerRadian * radialGrowthPerRadian) + (radial * radial));
        return Math.Min(searchStepPixels / angleSpeed, MaxAngleStepRadians);
    }

    private IEnumerable<(PointF Point, double Angle)> GetSpiralPoints(Size rectangleSize, double startAngle)
    {
        var radialGrowthPerRadian = GetSpiralStretchingSpeed(rectangleSize);
        var angleRadians = startAngle;

        while (true)
        {
            var radial = radialGrowthPerRadian * angleRadians;
            yield return (GetSpiralPoint(radial, angleRadians), angleRadians);

            angleRadians += GetAngleStep(radial, radialGrowthPerRadian);
        }
    }

    private PointF GetSpiralPoint(double radial, double angle)
    {
        var x = SpiralCenter.X + (radial * Math.Cos(angle));
        var y = SpiralCenter.Y + (radial * Math.Sin(angle));
        return new PointF((float)x, (float)y);
    }
}