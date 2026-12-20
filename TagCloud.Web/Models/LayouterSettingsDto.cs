namespace TagCloud.Web.Models;

public class LayouterSettingsDto
{
    public int CellSize { get; set; } = 5;
    public double SearchStepPixels { get; set; } = 1;
    public double TurnSpacingDivisor { get; set; } = 2;
}