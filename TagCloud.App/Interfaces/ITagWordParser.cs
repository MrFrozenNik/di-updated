using TagCloud.App.Model;

namespace TagCloud.App.Interfaces;

public interface ITagWordParser
{
    Task<IReadOnlyList<TagWord>> GetTagWordsAsync(string text, TextSettings settings);
}