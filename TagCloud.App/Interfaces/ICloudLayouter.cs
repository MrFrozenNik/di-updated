using System.Drawing;

namespace TagCloud.App.Interfaces;

public interface ICloudLayouter
{
    Rectangle PutNextRectangle(Size rectangleSize);
}