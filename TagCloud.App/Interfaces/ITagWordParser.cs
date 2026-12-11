namespace TagCloud.App.Interfaces;

using TagCloud.App.Model;

public interface ITagWordParser
{
    IReadOnlyList<TagWord> Parse(string text, string font);
}