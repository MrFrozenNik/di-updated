namespace TagCloud.App.Interfaces;

using TagCloud.App.Model;

public interface ITagWordParser
{
    Task<IReadOnlyList<TagWord>> Parse(string text, string font);
}