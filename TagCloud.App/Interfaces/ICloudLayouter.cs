namespace TagCloud.App.Interfaces;

using System.Drawing;

public interface ICloudLayouter
{
    Rectangle PutNextRectangle(Size rectangleSize);
}