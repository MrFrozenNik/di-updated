namespace TagCloud.Text;

using System.Drawing;
using SkiaSharp;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

public class HunspellParser : ITagWordParser
{
    public IReadOnlyList<TagWord> Parse(string text, string font)
    {
        const int fontSize = 24;
        using var typeFace = SKTypeface.FromFamilyName(font);
        using var skFont = new SKFont(typeFace, fontSize);
        var words = new List<TagWord>();
        foreach (var word in text.Split(' '))
        {
            skFont.MeasureText(word, out var bounds);
            var size = new Size((int)(Math.Ceiling(bounds.Width) + 1), (int)Math.Ceiling(bounds.Height) + 1);
            words.Add(new TagWord(word, size, fontSize));
        }

        return words;
    }
}