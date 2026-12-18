using Autofac;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

namespace TagCloud.Composition;

public class TagCloudGenerator(
    ITagWordParser parser,
    ITextMeasurer measurer,
    ICloudVisualizer visualizer,
    ILifetimeScope scope)
{
    public async Task<IReadOnlyList<byte[]>> GenerateAsync(
        string text,
        TextSettings textSettings,
        RenderSettings renderSettings,
        IReadOnlyList<LayouterSettings> layouterSettingsList)
    {
        var words = await parser.GetTagWordsAsync(text, textSettings);

        var measuredWords = measurer.Measure(words, renderSettings);

        return
        [
            .. layouterSettingsList.Select(setting =>
            {
                using var algorithmScope = scope.BeginLifetimeScope(builder => builder.Register(_ => setting));

                var layouter = algorithmScope.Resolve<ICloudLayouter>();

                var placedWords = measuredWords.Select(word => PlaceWord(word, layouter)).ToArray();
                var png = visualizer.Render(placedWords, renderSettings);
                return png;
            }),
        ];
    }

    private static PlacedWord PlaceWord(MeasuredWord word, ICloudLayouter layouter)
    {
        var bounds = layouter.PutNextRectangle(word.Size);
        return new PlacedWord(word.Text, bounds, word.FontSize);
    }
}