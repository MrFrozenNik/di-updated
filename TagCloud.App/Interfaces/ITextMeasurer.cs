using TagCloud.App.Model;

namespace TagCloud.App.Interfaces;

public interface ITextMeasurer
{
    IReadOnlyList<MeasuredWord> Measure(IReadOnlyList<TagWord> words, RenderSettings settings);
}