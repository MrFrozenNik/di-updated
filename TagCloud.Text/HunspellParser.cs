namespace TagCloud.Text;

using System.Drawing;
using SkiaSharp;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

public class HunspellParser : ITagWordParser
{
    private const int BaseFontSize = 14;
    private const int WeightStep = 4;

    public IReadOnlyList<TagWord> Parse(string text, string font)
    {
        using var typeFace = SKTypeface.FromFamilyName(font);

        var words = new List<TagWord>();
        foreach (var weightedWord in GetWeightedWords(text))
        {
            var fontSize = BaseFontSize + (WeightStep * weightedWord.Value);

            using var skFont = new SKFont(typeFace, fontSize);

            skFont.MeasureText(weightedWord.Key, out var bounds);
            var size = new Size((int)(Math.Ceiling(bounds.Width) + 1), (int)Math.Ceiling(bounds.Height) + 1);
            words.Add(new TagWord(weightedWord.Key, size, fontSize));
        }

        return words;
    }

    private static Dictionary<string, int> GetWeightedWords(string text)
    {
        var weightedWords = new Dictionary<string, int>();

        var words = text.Split(' ');
        foreach (var word in words)
        {
            if (!weightedWords.TryAdd(word, 1))
            {
                weightedWords[word] += 1;
            }
        }

        return weightedWords;
    }
}