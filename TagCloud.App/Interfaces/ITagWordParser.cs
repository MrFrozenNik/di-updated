namespace TagCloud.App.Interfaces;

using TagCloud.App.Model;

public interface ITagWordParser
{
    Task<IReadOnlyList<TagWord>> GetTagWordsAsync(string text, string font);
}